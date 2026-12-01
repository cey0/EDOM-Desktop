' =====================================================================
' SPESIFIKASI FINAL FUZZY MAMDANI EDOM - v1.0 (dibekukan 1 Desember 2026)
' =====================================================================
' Parameter di file ini adalah acuan tetap. Angka kurva, basis aturan,
' normalisasi, dan predikat TIDAK diubah tanpa menaikkan SpecVersion dan
' memperbarui dokumen "Spesifikasi Final Fuzzy Mamdani EDOM".
'
' Input  : 4 rata-rata kompetensi (Pedagogik, Profesional, Kepribadian,
'          Sosial), domain 1,0 - 5,0. Butir pernyataan hanya penyusun
'          rata-rata, bukan input langsung.
' Output : 1 skor EDOM 0 - 100 + predikat.
' Metode : Mamdani - 5 himpunan segitiga per input, 15 aturan (10 aturan
'          laporan + 5 aturan cakupan), implikasi min, agregasi max,
'          defuzzifikasi centroid, normalisasi 0 - 100.
' Alur   : fuzzifikasi -> implikasi -> agregasi -> defuzzifikasi -> normalisasi.

Public Class FuzzySet
    Public ReadOnly Property Name As String
    Public ReadOnly Property A As Double
    Public ReadOnly Property B As Double
    Public ReadOnly Property C As Double

    Public Sub New(name As String, a As Double, b As Double, c As Double)
        Me.Name = name
        Me.A = a
        Me.B = b
        Me.C = c
    End Sub

    ''' Derajat keanggotaan kurva segitiga (a, b, c).
    ''' Sisi a = b atau b = c diperlakukan sebagai bahu (nilai 1 sampai tepi domain).
    Public Function Mu(x As Double) As Double
        If x < A OrElse x > C Then Return 0.0
        If A = B AndAlso x <= B Then Return 1.0
        If B = C AndAlso x >= B Then Return 1.0
        If x = B Then Return 1.0
        If x < B Then Return (x - A) / (B - A)
        Return (C - x) / (C - B)
    End Function
End Class

Public Class FuzzyRule
    Public Property Number As Integer
    Public Property Text As String
    Public Property Output As FuzzySet
    Public Property Evaluate As Func(Of Double(), Double)
    Public Property Alpha As Double
End Class

Public Class FuzzyResult
    Public Property Score As Double
    Public Property Predikat As String
    Public Property Inputs As Double()
    Public Property Rules As List(Of FuzzyRule)
    ''' True bila tidak ada rule yang menyala dan skor dihitung dengan pemetaan linear cadangan.
    Public Property UsedFallback As Boolean
End Class

Public Module FuzzyMamdani
    ''' Versi spesifikasi final. Naikkan bila parameter fuzzy berubah.
    Public Const SpecVersion As String = "1.0"

    Public Const InputMin As Double = 1.0
    Public Const InputMax As Double = 5.0
    Public Const ScoreMin As Double = 0.0
    Public Const ScoreMax As Double = 100.0

    ' Diskritisasi domain output untuk perhitungan centroid.
    Private Const SampleStep As Double = 0.5

    ' Centroid himpunan terluar (SK dan SB) dipakai untuk memetakan hasil ke 0-100 penuh.
    Private _centroidMin As Double = Double.NaN
    Private _centroidMax As Double = Double.NaN

    ' Himpunan fuzzy variabel input.
    Public ReadOnly SangatKurang As New FuzzySet("Sangat Kurang", 1.0, 1.0, 2.5)
    Public ReadOnly Kurang As New FuzzySet("Kurang", 1.0, 2.0, 3.0)
    Public ReadOnly Cukup As New FuzzySet("Cukup", 2.0, 3.0, 4.0)
    Public ReadOnly Baik As New FuzzySet("Baik", 3.0, 4.0, 5.0)
    Public ReadOnly SangatBaik As New FuzzySet("Sangat Baik", 3.5, 5.0, 5.0)

    ' Himpunan fuzzy variabel output (skor 0 - 100).
    Public ReadOnly SkorSangatKurang As New FuzzySet("Sangat Kurang", 0.0, 0.0, 25.0)
    Public ReadOnly SkorKurang As New FuzzySet("Kurang", 0.0, 25.0, 50.0)
    Public ReadOnly SkorCukup As New FuzzySet("Cukup", 25.0, 50.0, 75.0)
    Public ReadOnly SkorBaik As New FuzzySet("Baik", 50.0, 75.0, 100.0)
    Public ReadOnly SkorSangatBaik As New FuzzySet("Sangat Baik", 80.0, 100.0, 100.0)

    ''' Menjalankan inferensi Mamdani untuk empat rata-rata kompetensi.
    Public Function Evaluate(pedagogik As Double, profesional As Double,
                             kepribadian As Double, sosial As Double) As FuzzyResult
        Dim inputs = {ClampInput(pedagogik), ClampInput(profesional),
                      ClampInput(kepribadian), ClampInput(sosial)}

        Dim rules = BuildRules()
        Dim firing = 0.0
        For Each rule In rules
            rule.Alpha = rule.Evaluate(inputs)
            firing += rule.Alpha
        Next

        Dim result As New FuzzyResult With {
            .Inputs = inputs,
            .Rules = rules
        }

        If firing <= 0 Then
            ' Tidak ada rule yang terpenuhi (kombinasi di luar basis aturan):
            ' pakai pemetaan linear 1-5 ke 0-100 sebagai cadangan.
            result.UsedFallback = True
            result.Score = LinearFallback(inputs)
        Else
            result.Score = Normalize(Centroid(rules, inputs))
        End If

        result.Predikat = Predikat(result.Score)
        Return result
    End Function

    ''' Predikat kinerja = himpunan output dengan derajat keanggotaan tertinggi pada skor akhir.
    Public Function Predikat(score As Double) As String
        Dim sets = {SkorSangatKurang, SkorKurang, SkorCukup, SkorBaik, SkorSangatBaik}
        Dim best = sets(0)
        For Each candidate In sets
            If candidate.Mu(score) > best.Mu(score) Then best = candidate
        Next
        Return best.Name
    End Function

    ''' 10 basis aturan sesuai laporan. Aturan "salah satu/dua kompetensi" dievaluasi
    ''' sebagai OR atas semua kombinasi kompetensi yang mungkin, sehingga derajat
    ''' keanggotaan tetap fuzzy (bukan klasifikasi tegas seperti if-else).
    Private Function BuildRules() As List(Of FuzzyRule)
        Dim rules As New List(Of FuzzyRule)

        ' Rule #1: semua Sangat Baik.
        rules.Add(CreateRule(1, "IF Pedagogik SB AND Profesional SB AND Kepribadian SB AND Sosial SB THEN EDOM Sangat Baik",
                       SkorSangatBaik, Function(x) AllOf(x, SangatBaik)))

        ' Rule #2: salah satu Baik, sisanya Sangat Baik.
        rules.Add(CreateRule(2, "IF salah satu kompetensi B AND kompetensi lainnya SB THEN EDOM Sangat Baik",
                       SkorSangatBaik, Function(x) OneOf(x, Baik, SangatBaik)))

        ' Rule #3: dua Sangat Baik dan dua Baik.
        rules.Add(CreateRule(3, "IF dua kompetensi SB AND dua kompetensi B THEN EDOM Baik",
                       SkorBaik, Function(x) TwoOf(x, SangatBaik, Baik)))

        ' Rule #4: dua Cukup dan dua Baik.
        rules.Add(CreateRule(4, "IF dua kompetensi C AND dua kompetensi B THEN EDOM Baik",
                       SkorBaik, Function(x) TwoOf(x, Cukup, Baik)))

        ' Rule #5: semua Cukup.
        rules.Add(CreateRule(5, "IF Pedagogik C AND Profesional C AND Kepribadian C AND Sosial C THEN EDOM Cukup",
                       SkorCukup, Function(x) AllOf(x, Cukup)))

        ' Rule #6: salah satu Baik, sisanya Cukup.
        rules.Add(CreateRule(6, "IF salah satu kompetensi B AND kompetensi lainnya C THEN EDOM Cukup",
                       SkorCukup, Function(x) OneOf(x, Baik, Cukup)))

        ' Rule #7: salah satu Kurang, sisanya Cukup.
        rules.Add(CreateRule(7, "IF salah satu kompetensi K AND kompetensi lainnya C THEN EDOM Kurang",
                       SkorKurang, Function(x) OneOf(x, Kurang, Cukup)))

        ' Rule #8: semua Kurang.
        rules.Add(CreateRule(8, "IF Pedagogik K AND Profesional K AND Kepribadian K AND Sosial K THEN EDOM Kurang",
                       SkorKurang, Function(x) AllOf(x, Kurang)))

        ' Rule #9: salah satu Sangat Kurang, sisanya Kurang.
        rules.Add(CreateRule(9, "IF salah satu kompetensi SK AND kompetensi lainnya K THEN EDOM Sangat Kurang",
                       SkorSangatKurang, Function(x) OneOf(x, SangatKurang, Kurang)))

        ' Rule #10: semua Sangat Kurang.
        rules.Add(CreateRule(10, "IF Pedagogik SK AND Profesional SK AND Kepribadian SK AND Sosial SK THEN EDOM Sangat Kurang",
                       SkorSangatKurang, Function(x) AllOf(x, SangatKurang)))

        ' Aturan cakupan: melengkapi 10 aturan di atas agar seluruh kombinasi tercover
        ' dan penurunan kecil tetap terasa. Derajat tiap tingkat = rata-rata derajat
        ' keanggotaan keempat kompetensi pada tingkat tersebut.
        rules.Add(CoverageRule(11, SkorSangatKurang, SangatKurang))
        rules.Add(CoverageRule(12, SkorKurang, Kurang))
        rules.Add(CoverageRule(13, SkorCukup, Cukup))
        rules.Add(CoverageRule(14, SkorBaik, Baik))
        rules.Add(CoverageRule(15, SkorSangatBaik, SangatBaik))

        Return rules
    End Function

    Private Function CoverageRule(number As Integer, output As FuzzySet, level As FuzzySet) As FuzzyRule
        Return New FuzzyRule With {
            .Number = number,
            .Text = "IF rata-rata derajat " & level.Name & " keempat kompetensi THEN EDOM " & output.Name,
            .Output = output,
            .Evaluate = Function(x) MeanOf(x, level)
        }
    End Function

    Private Function MeanOf(x As Double(), level As FuzzySet) As Double
        Dim total = 0.0
        For Each value In x
            total += level.Mu(value)
        Next
        Return total / x.Length
    End Function

    Private Function CreateRule(number As Integer, text As String, output As FuzzySet,
                          evaluate As Func(Of Double(), Double)) As FuzzyRule
        Return New FuzzyRule With {
            .Number = number,
            .Text = text,
            .Output = output,
            .Evaluate = evaluate
        }
    End Function

    ' AND pada antecedent = min.
    Private Function AllOf(x As Double(), fuzzySet As FuzzySet) As Double
        Dim mu = 1.0
        For Each value In x
            mu = Math.Min(mu, fuzzySet.Mu(value))
        Next
        Return mu
    End Function

    ' "Salah satu X, sisanya Y" = max atas pilihan kompetensi yang berperan sebagai X.
    Private Function OneOf(x As Double(), one As FuzzySet, rest As FuzzySet) As Double
        Dim best = 0.0
        For i = 0 To x.Length - 1
            Dim mu = one.Mu(x(i))
            For j = 0 To x.Length - 1
                If j <> i Then mu = Math.Min(mu, rest.Mu(x(j)))
            Next
            best = Math.Max(best, mu)
        Next
        Return best
    End Function

    ' "Dua X dan dua Y" = max atas semua pasangan kompetensi yang berperan sebagai X.
    Private Function TwoOf(x As Double(), first As FuzzySet, second As FuzzySet) As Double
        Dim best = 0.0
        For i = 0 To x.Length - 1
            For j = i + 1 To x.Length - 1
                Dim mu = Math.Min(first.Mu(x(i)), first.Mu(x(j)))
                For k = 0 To x.Length - 1
                    If k <> i AndAlso k <> j Then mu = Math.Min(mu, second.Mu(x(k)))
                Next
                best = Math.Max(best, mu)
            Next
        Next
        Return best
    End Function

    ' Implikasi min + agregasi max, lalu centroid (center of area) diskrit.
    Private Function Centroid(rules As List(Of FuzzyRule), inputs As Double()) As Double
        Dim numerator = 0.0
        Dim denominator = 0.0
        Dim z = ScoreMin
        Do While z <= ScoreMax
            Dim mu = 0.0
            For Each rule In rules
                If rule.Alpha > 0 Then
                    mu = Math.Max(mu, Math.Min(rule.Alpha, rule.Output.Mu(z)))
                End If
            Next
            numerator += z * mu
            denominator += mu
            z += SampleStep
        Loop
        If denominator <= 0 Then Return LinearFallback(inputs)
        Return numerator / denominator
    End Function

    ''' Centroid himpunan Sangat Kurang (8,2) dan Sangat Baik (93,5) tidak mencapai tepi
    ''' domain 0-100. Hasil centroid dipetakan ulang ke 0-100 agar kondisi sempurna = 100
    ''' dan kondisi terburuk = 0.
    Private Function Normalize(raw As Double) As Double
        If Double.IsNaN(_centroidMin) Then
            _centroidMin = SetCentroid(SkorSangatKurang)
            _centroidMax = SetCentroid(SkorSangatBaik)
        End If
        If _centroidMax <= _centroidMin Then Return raw
        Return Math.Clamp((raw - _centroidMin) / (_centroidMax - _centroidMin) * ScoreMax, ScoreMin, ScoreMax)
    End Function

    Private Function SetCentroid(fuzzySet As FuzzySet) As Double
        Dim numerator = 0.0
        Dim denominator = 0.0
        Dim z = ScoreMin
        Do While z <= ScoreMax
            Dim mu = fuzzySet.Mu(z)
            numerator += z * mu
            denominator += mu
            z += SampleStep
        Loop
        Return If(denominator > 0, numerator / denominator, 0.0)
    End Function

    Private Function LinearFallback(x As Double()) As Double
        Dim total = 0.0
        For Each value In x
            total += value
        Next
        Dim average = total / x.Length
        Return (average - InputMin) / (InputMax - InputMin) * (ScoreMax - ScoreMin)
    End Function

    Private Function ClampInput(value As Double) As Double
        Return Math.Clamp(value, InputMin, InputMax)
    End Function
End Module

''' Menghubungkan data penilaian aplikasi dengan mesin inferensi fuzzy.
Public Module EdomEvaluation
    ''' Rata-rata satu kompetensi dari butir yang sudah dijawab.
    ''' Bila belum ada jawaban, dipakai nilai demo pada SampleData.Aspects.
    Public Function AspectScore(code As String) As Double
        Dim answered = 0
        Dim total = 0.0
        For Each question In SampleData.Questions
            If question.Aspect = code AndAlso question.Value > 0 Then
                answered += 1
                total += question.Value
            End If
        Next
        If answered > 0 Then Return total / answered
        ' Belum ada jawaban: kompetensi dianggap paling rendah, bukan nilai contoh,
        ' supaya form kosong tidak menampilkan skor tinggi.
        Return 1.0
    End Function

    ''' Empat input fuzzy: Pedagogik (A), Profesional (B), Kepribadian (C), Sosial (D).
    Public Function CompetencyScores() As Double()
        Return {AspectScore("A"), AspectScore("B"), AspectScore("C"), AspectScore("D")}
    End Function

    Public Function Current() As FuzzyResult
        Dim scores = CompetencyScores()
        Return FuzzyMamdani.Evaluate(scores(0), scores(1), scores(2), scores(3))
    End Function
End Module
