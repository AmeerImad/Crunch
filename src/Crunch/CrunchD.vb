Public Class CrunchD
    Dim AE3, link, x1, x2, x3, x4, x5, x6, x7, x8, x9, x10, x11, x12, x13, x14, x15, x16, x17, x18, x19, x20, x21, x22, x23, x24, x25, x26, x27, x28, x29, x30, x31, x32, x33, x34, x35, x36, x37, x38, x39, x40, x41, x42, x43, x44, x45, x46, x47, x48, x49, x50, x51, x52, x53, x54, x55, x56, x57, x58, x59, x60 As String
    Dim AE
    Dim s, x, g As Integer
    ' زر البدء
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ListBox1.Items.Clear()
        x = 0
        g = 0
        s = 0

        ' التحقق من المدخلات قبل البدء
        If TextBox1.Text = "" Then
            MsgBox("Enter the characters to use")
            Return
        End If
        If (TextBox2.Text <> "" And Not Integer.TryParse(TextBox2.Text, x)) Or (TextBox3.Text <> "" And Not Integer.TryParse(TextBox3.Text, g)) Then
            MsgBox("Length must be a whole number")
            Return
        End If
        If x < 0 Or g < 0 Or x > 25 Or g > 25 Then
            MsgBox("Length must be between 1 and 25")
            Return
        End If
        If x <> 0 And g <> 0 And x > g Then
            MsgBox("The first length must not be bigger than the second")
            Return
        End If

        ' كان الزر يبقى معطلاً بعد أول تشغيل؛ الآن يعود للعمل دائماً
        Button4.Enabled = False
        Try
            If x = 0 And g = 0 Then
                If TextBox4.Text = "" Then
                    tI22()
                Else
                    tI2()
                End If

            ElseIf g <> 0 Then
                If x = 0 Then x = 1
                If TextBox4.Text = "" Then
                    Ti3()
                Else
                    Ti4()
                End If

            Else
                s = x
                If TextBox4.Text = "" Then
                    Ti11()
                Else
                    Ti1()
                End If
            End If
        Catch ex As Exception
            MsgBox("Could not finish: " & ex.Message)
        Finally
            Button4.Enabled = True
        End Try

    End Sub
    'زر خذف الايتم في الست
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ListBox1.Items.Clear()
    End Sub

    Sub Ti1()
        Dim Fso = CreateObject("Scripting.FileSystemObject")
        Dim AE = Fso.CreateTextFile(TextBox4.Text)
        '==============================================================    1
        If s = 1 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)

                ListBox1.Items.Add(x1)
                AE.WriteLine(x1)

            Next
            '==============================================================  2
        ElseIf s = 2 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)


                    ListBox1.Items.Add(x1 & x2)
                    AE.WriteLine(x1 & x2)

                Next
            Next
            '==============================================================  3
        ElseIf s = 3 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)

                        ListBox1.Items.Add(x1 & x2 & x3)
                        AE.WriteLine(x1 & x2 & x3)

                    Next
                Next
            Next
            '==============================================================  4
        ElseIf s = 4 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            ListBox1.Items.Add(x1 & x2 & x3 & x4)
                            AE.WriteLine(x1 & x2 & x3 & x4)
                        Next
                    Next
                Next
            Next
            '==============================================================  5
        ElseIf s = 5 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  6
        ElseIf s = 6 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  7
        ElseIf s = 7 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  8
        ElseIf s = 8 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  9
        ElseIf s = 9 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  10
        ElseIf s = 10 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  11
        ElseIf s = 11 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  12
        ElseIf s = 12 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  13
        ElseIf s = 13 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  14
        ElseIf s = 14 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  15
        ElseIf s = 15 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  16
        ElseIf s = 16 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  17
        ElseIf s = 17 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  18
        ElseIf s = 18 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  19
        ElseIf s = 19 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    For a19 = 1 To Len(TextBox1.Text)
                                                                                        x19 = Mid(TextBox1.Text, a19, 1)
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  20
        ElseIf s = 20 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    For a19 = 1 To Len(TextBox1.Text)
                                                                                        x19 = Mid(TextBox1.Text, a19, 1)
                                                                                        For a20 = 1 To Len(TextBox1.Text)
                                                                                            x20 = Mid(TextBox1.Text, a20, 1)
                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  21
        ElseIf s = 21 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)

                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)

                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  22
        ElseIf s = 22 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)
                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  23
        ElseIf s = 23 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  24
        ElseIf s = 24 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        For a24 = 1 To Len(AE3)
                                                                                                            x24 = Mid(AE3, a24, 1)
                                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                        Next
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  25
        ElseIf s = 25 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        For a24 = 1 To Len(AE3)
                                                                                                            x24 = Mid(AE3, a24, 1)
                                                                                                            For a25 = 1 To Len(AE3)
                                                                                                                x25 = Mid(AE3, a25, 1)
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                            Next
                                                                                                        Next
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
        End If
        AE.Close()
        Button4.Enabled = True


    End Sub
    Sub Ti11()
        'Dim Fso = CreateObject("Scripting.FileSystemObject")
        'Dim AE = Fso.CreateTextFile(TextBox4.Text)
        '==============================================================    1
        If s = 1 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)

                ListBox1.Items.Add(x1)
                'AE.WriteLine(x1)

            Next
            '==============================================================  2
        ElseIf s = 2 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)


                    ListBox1.Items.Add(x1 & x2)
                    'AE.WriteLine(x1 & x2)

                Next
            Next
            '==============================================================  3
        ElseIf s = 3 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)

                        ListBox1.Items.Add(x1 & x2 & x3)
                        'AE.WriteLine(x1 & x2 & x3)

                    Next
                Next
            Next
            '==============================================================  4
        ElseIf s = 4 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            ListBox1.Items.Add(x1 & x2 & x3 & x4)
                            'AE.WriteLine(x1 & x2 & x3 & x4)
                        Next
                    Next
                Next
            Next
            '==============================================================  5
        ElseIf s = 5 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  6
        ElseIf s = 6 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  7
        ElseIf s = 7 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  8
        ElseIf s = 8 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  9
        ElseIf s = 9 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  10
        ElseIf s = 10 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  11
        ElseIf s = 11 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  12
        ElseIf s = 12 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  13
        ElseIf s = 13 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  14
        ElseIf s = 14 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  15
        ElseIf s = 15 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  16
        ElseIf s = 16 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  17
        ElseIf s = 17 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  18
        ElseIf s = 18 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  19
        ElseIf s = 19 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    For a19 = 1 To Len(TextBox1.Text)
                                                                                        x19 = Mid(TextBox1.Text, a19, 1)
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  20
        ElseIf s = 20 Then
            For a1 = 1 To Len(TextBox1.Text)
                x1 = Mid(TextBox1.Text, a1, 1)
                For a2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, a2, 1)
                    For a3 = 1 To Len(TextBox1.Text)
                        x3 = Mid(TextBox1.Text, a3, 1)
                        For a4 = 1 To Len(TextBox1.Text)
                            x4 = Mid(TextBox1.Text, a4, 1)
                            For a5 = 1 To Len(TextBox1.Text)
                                x5 = Mid(TextBox1.Text, a5, 1)
                                For a6 = 1 To Len(TextBox1.Text)
                                    x6 = Mid(TextBox1.Text, a6, 1)
                                    For a7 = 1 To Len(TextBox1.Text)
                                        x7 = Mid(TextBox1.Text, a7, 1)
                                        For a8 = 1 To Len(TextBox1.Text)
                                            x8 = Mid(TextBox1.Text, a8, 1)
                                            For a9 = 1 To Len(TextBox1.Text)
                                                x9 = Mid(TextBox1.Text, a9, 1)
                                                For a10 = 1 To Len(TextBox1.Text)
                                                    x10 = Mid(TextBox1.Text, a10, 1)
                                                    For a11 = 1 To Len(TextBox1.Text)
                                                        x11 = Mid(TextBox1.Text, a11, 1)
                                                        For a12 = 1 To Len(TextBox1.Text)
                                                            x12 = Mid(TextBox1.Text, a12, 1)
                                                            For a13 = 1 To Len(TextBox1.Text)
                                                                x13 = Mid(TextBox1.Text, a13, 1)
                                                                For a14 = 1 To Len(TextBox1.Text)
                                                                    x14 = Mid(TextBox1.Text, a14, 1)
                                                                    For a15 = 1 To Len(TextBox1.Text)
                                                                        x15 = Mid(TextBox1.Text, a15, 1)
                                                                        For a16 = 1 To Len(TextBox1.Text)
                                                                            x16 = Mid(TextBox1.Text, a16, 1)
                                                                            For a17 = 1 To Len(TextBox1.Text)
                                                                                x17 = Mid(TextBox1.Text, a17, 1)
                                                                                For a18 = 1 To Len(TextBox1.Text)
                                                                                    x18 = Mid(TextBox1.Text, a18, 1)
                                                                                    For a19 = 1 To Len(TextBox1.Text)
                                                                                        x19 = Mid(TextBox1.Text, a19, 1)
                                                                                        For a20 = 1 To Len(TextBox1.Text)
                                                                                            x20 = Mid(TextBox1.Text, a20, 1)
                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  21
        ElseIf s = 21 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)

                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)

                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  22
        ElseIf s = 22 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)
                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  23
        ElseIf s = 23 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  24
        ElseIf s = 24 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        For a24 = 1 To Len(AE3)
                                                                                                            x24 = Mid(AE3, a24, 1)
                                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                        Next
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
            '==============================================================  25
        ElseIf s = 25 Then
            For a1 = 1 To Len(AE3)
                x1 = Mid(AE3, a1, 1)
                For a2 = 1 To Len(AE3)
                    x2 = Mid(AE3, a2, 1)
                    For a3 = 1 To Len(AE3)
                        x3 = Mid(AE3, a3, 1)
                        For a4 = 1 To Len(AE3)
                            x4 = Mid(AE3, a4, 1)
                            For a5 = 1 To Len(AE3)
                                x5 = Mid(AE3, a5, 1)
                                For a6 = 1 To Len(AE3)
                                    x6 = Mid(AE3, a6, 1)
                                    For a7 = 1 To Len(AE3)
                                        x7 = Mid(AE3, a7, 1)
                                        For a8 = 1 To Len(AE3)
                                            x8 = Mid(AE3, a8, 1)
                                            For a9 = 1 To Len(AE3)
                                                x9 = Mid(AE3, a9, 1)
                                                For a10 = 1 To Len(AE3)
                                                    x10 = Mid(AE3, a10, 1)
                                                    For a11 = 1 To Len(AE3)
                                                        x11 = Mid(AE3, a11, 1)
                                                        For a12 = 1 To Len(AE3)
                                                            x12 = Mid(AE3, a12, 1)
                                                            For a13 = 1 To Len(AE3)
                                                                x13 = Mid(AE3, a13, 1)
                                                                For a14 = 1 To Len(AE3)
                                                                    x14 = Mid(AE3, a14, 1)
                                                                    For a15 = 1 To Len(AE3)
                                                                        x15 = Mid(AE3, a15, 1)
                                                                        For a16 = 1 To Len(AE3)
                                                                            x16 = Mid(AE3, a16, 1)
                                                                            For a17 = 1 To Len(AE3)
                                                                                x17 = Mid(AE3, a17, 1)
                                                                                For a18 = 1 To Len(AE3)
                                                                                    x18 = Mid(AE3, a18, 1)
                                                                                    For a19 = 1 To Len(AE3)
                                                                                        x19 = Mid(AE3, a19, 1)
                                                                                        For a20 = 1 To Len(AE3)
                                                                                            x20 = Mid(AE3, a20, 1)
                                                                                            For a21 = 1 To Len(AE3)
                                                                                                x21 = Mid(AE3, a21, 1)
                                                                                                For a22 = 1 To Len(AE3)
                                                                                                    x22 = Mid(AE3, a22, 1)

                                                                                                    For a23 = 1 To Len(AE3)
                                                                                                        x23 = Mid(AE3, a23, 1)
                                                                                                        For a24 = 1 To Len(AE3)
                                                                                                            x24 = Mid(AE3, a24, 1)
                                                                                                            For a25 = 1 To Len(AE3)
                                                                                                                x25 = Mid(AE3, a25, 1)
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                            Next
                                                                                                        Next
                                                                                                    Next

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            Next
        End If
        'AE.Close()
        Button4.Enabled = True


    End Sub

    Sub tI2()
        Dim Fso = CreateObject("Scripting.FileSystemObject")
        Dim AE = Fso.CreateTextFile(TextBox4.Text)


        For i1 = 1 To Len(TextBox1.Text)
            x1 = Mid(TextBox1.Text, i1, 1)


            If Mid(TextBox1.Text, 2, 1) <> "" Then
                '-----
                For i2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, i2, 1)

                    If Mid(TextBox1.Text, 3, 1) <> "" Then
                        '======
                        '-----
                        For i3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, i3, 1)

                            If Mid(TextBox1.Text, 4, 1) <> "" Then
                                For i4 = 1 To Len(TextBox1.Text)
                                    x4 = Mid(TextBox1.Text, i4, 1)

                                    If Mid(TextBox1.Text, 5, 1) <> "" Then
                                        For i5 = 1 To Len(TextBox1.Text)
                                            x5 = Mid(TextBox1.Text, i5, 1)

                                            If Mid(TextBox1.Text, 6, 1) <> "" Then
                                                For i6 = 1 To Len(TextBox1.Text)
                                                    x6 = Mid(TextBox1.Text, i6, 1)

                                                    If Mid(TextBox1.Text, 7, 1) <> "" Then
                                                        For i7 = 1 To Len(TextBox1.Text)
                                                            x7 = Mid(TextBox1.Text, i7, 1)

                                                            If Mid(TextBox1.Text, 8, 1) <> "" Then
                                                                For i8 = 1 To Len(TextBox1.Text)
                                                                    x8 = Mid(TextBox1.Text, i8, 1)

                                                                    If Mid(TextBox1.Text, 9, 1) <> "" Then
                                                                        For i9 = 1 To Len(TextBox1.Text)
                                                                            x9 = Mid(TextBox1.Text, i9, 1)

                                                                            If Mid(TextBox1.Text, 10, 1) <> "" Then
                                                                                For i10 = 1 To Len(TextBox1.Text)
                                                                                    x10 = Mid(TextBox1.Text, i10, 1)

                                                                                    If Mid(TextBox1.Text, 11, 1) <> "" Then
                                                                                        For i11 = 1 To Len(TextBox1.Text)
                                                                                            x11 = Mid(TextBox1.Text, i11, 1)

                                                                                            If Mid(TextBox1.Text, 12, 1) <> "" Then
                                                                                                For i12 = 1 To Len(TextBox1.Text)
                                                                                                    x12 = Mid(TextBox1.Text, i12, 1)

                                                                                                    If Mid(TextBox1.Text, 13, 1) <> "" Then
                                                                                                        For i13 = 1 To Len(TextBox1.Text)
                                                                                                            x13 = Mid(TextBox1.Text, i13, 1)

                                                                                                            If Mid(TextBox1.Text, 14, 1) <> "" Then
                                                                                                                For i14 = 1 To Len(TextBox1.Text)
                                                                                                                    x14 = Mid(TextBox1.Text, i14, 1)

                                                                                                                    If Mid(TextBox1.Text, 15, 1) <> "" Then
                                                                                                                        For i15 = 1 To Len(TextBox1.Text)
                                                                                                                            x15 = Mid(TextBox1.Text, i15, 1)
                                                                                                                            If Mid(TextBox1.Text, 16, 1) <> "" Then
                                                                                                                                For i16 = 1 To Len(TextBox1.Text)
                                                                                                                                    x16 = Mid(TextBox1.Text, i16, 1)
                                                                                                                                    If Mid(TextBox1.Text, 17, 1) <> "" Then
                                                                                                                                        For i17 = 1 To Len(TextBox1.Text)
                                                                                                                                            x17 = Mid(TextBox1.Text, i17, 1)
                                                                                                                                            If Mid(TextBox1.Text, 18, 1) <> "" Then
                                                                                                                                                For i18 = 1 To Len(TextBox1.Text)
                                                                                                                                                    x18 = Mid(TextBox1.Text, i18, 1)
                                                                                                                                                    If Mid(TextBox1.Text, 19, 1) <> "" Then
                                                                                                                                                        For i19 = 1 To Len(TextBox1.Text)
                                                                                                                                                            x19 = Mid(TextBox1.Text, i19, 1)
                                                                                                                                                            If Mid(TextBox1.Text, 20, 1) <> "" Then
                                                                                                                                                                For i20 = 1 To Len(TextBox1.Text)
                                                                                                                                                                    x20 = Mid(TextBox1.Text, i20, 1)
                                                                                                                                                                    If Mid(TextBox1.Text, 21, 1) <> "" Then
                                                                                                                                                                        For i21 = 1 To Len(TextBox1.Text)
                                                                                                                                                                            x21 = Mid(TextBox1.Text, i21, 1)
                                                                                                                                                                            If Mid(TextBox1.Text, 22, 1) <> "" Then
                                                                                                                                                                                For i22 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                    x22 = Mid(TextBox1.Text, i22, 1)
                                                                                                                                                                                    If Mid(TextBox1.Text, 23, 1) <> "" Then
                                                                                                                                                                                        For i23 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                            x23 = Mid(TextBox1.Text, i23, 1)
                                                                                                                                                                                            If Mid(TextBox1.Text, 24, 1) <> "" Then
                                                                                                                                                                                                For i24 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                                    x24 = Mid(TextBox1.Text, i24, 1)
                                                                                                                                                                                                    If Mid(TextBox1.Text, 25, 1) <> "" Then
                                                                                                                                                                                                        For i25 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                                            x25 = Mid(TextBox1.Text, i25, 1)
                                                                                                                                                                                                            If Mid(TextBox1.Text, 26, 1) <> "" Then
                                                                                                                                                                                                                MsgBox("The lin is big")
                                                                                                                                                                                                            Else
                                                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                                                                                                            End If
                                                                                                                                                                                                        Next
                                                                                                                                                                                                    Else
                                                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                                                                                                    End If
                                                                                                                                                                                                Next
                                                                                                                                                                                            Else
                                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                                                                                                            End If
                                                                                                                                                                                        Next
                                                                                                                                                                                    Else
                                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                                                                                                    End If
                                                                                                                                                                                Next
                                                                                                                                                                            Else
                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                                                                                            End If
                                                                                                                                                                        Next
                                                                                                                                                                    Else
                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                                                                                    End If
                                                                                                                                                                Next
                                                                                                                                                            Else
                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                                                                                            End If
                                                                                                                                                        Next
                                                                                                                                                    Else
                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                                                                                    End If
                                                                                                                                                Next
                                                                                                                                            Else
                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                                                                            End If
                                                                                                                                        Next
                                                                                                                                    Else
                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                                                                    End If
                                                                                                                                Next
                                                                                                                            Else
                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                                                                            End If
                                                                                                                        Next
                                                                                                                    Else
                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                                                                    End If
                                                                                                                Next
                                                                                                            Else
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                                                            End If

                                                                                                        Next
                                                                                                    Else
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                                                    End If

                                                                                                Next
                                                                                            Else
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                                                            End If

                                                                                        Next
                                                                                    Else
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                                                    End If

                                                                                Next
                                                                            Else
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                                            End If

                                                                        Next
                                                                    Else
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                                    End If

                                                                Next
                                                            Else
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                                            End If

                                                        Next
                                                    Else
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                                    End If

                                                Next
                                            Else
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                            End If

                                        Next
                                    Else
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4)
                                        AE.WriteLine(x1 & x2 & x3 & x4)
                                    End If

                                Next
                            Else
                                ListBox1.Items.Add(x1 & x2 & x3)
                                AE.WriteLine(x1 & x2 & x3)
                            End If

                        Next
                        '=====
                    Else
                        ListBox1.Items.Add(x1 & x2)
                        AE.WriteLine(x1 & x2)
                    End If

                Next
            Else
                ListBox1.Items.Add(x1)
                AE.WriteLine(x1)

            End If
        Next
        AE.Close()
        Button4.Enabled = True


    End Sub
    Sub tI22()
        'Dim Fso = CreateObject("Scripting.FileSystemObject")
        'Dim AE = Fso.CreateTextFile(TextBox4.Text)


        For i1 = 1 To Len(TextBox1.Text)
            x1 = Mid(TextBox1.Text, i1, 1)


            If Mid(TextBox1.Text, 2, 1) <> "" Then
                '-----
                For i2 = 1 To Len(TextBox1.Text)
                    x2 = Mid(TextBox1.Text, i2, 1)

                    If Mid(TextBox1.Text, 3, 1) <> "" Then
                        '======
                        '-----
                        For i3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, i3, 1)

                            If Mid(TextBox1.Text, 4, 1) <> "" Then
                                For i4 = 1 To Len(TextBox1.Text)
                                    x4 = Mid(TextBox1.Text, i4, 1)

                                    If Mid(TextBox1.Text, 5, 1) <> "" Then
                                        For i5 = 1 To Len(TextBox1.Text)
                                            x5 = Mid(TextBox1.Text, i5, 1)

                                            If Mid(TextBox1.Text, 6, 1) <> "" Then
                                                For i6 = 1 To Len(TextBox1.Text)
                                                    x6 = Mid(TextBox1.Text, i6, 1)

                                                    If Mid(TextBox1.Text, 7, 1) <> "" Then
                                                        For i7 = 1 To Len(TextBox1.Text)
                                                            x7 = Mid(TextBox1.Text, i7, 1)

                                                            If Mid(TextBox1.Text, 8, 1) <> "" Then
                                                                For i8 = 1 To Len(TextBox1.Text)
                                                                    x8 = Mid(TextBox1.Text, i8, 1)

                                                                    If Mid(TextBox1.Text, 9, 1) <> "" Then
                                                                        For i9 = 1 To Len(TextBox1.Text)
                                                                            x9 = Mid(TextBox1.Text, i9, 1)

                                                                            If Mid(TextBox1.Text, 10, 1) <> "" Then
                                                                                For i10 = 1 To Len(TextBox1.Text)
                                                                                    x10 = Mid(TextBox1.Text, i10, 1)

                                                                                    If Mid(TextBox1.Text, 11, 1) <> "" Then
                                                                                        For i11 = 1 To Len(TextBox1.Text)
                                                                                            x11 = Mid(TextBox1.Text, i11, 1)

                                                                                            If Mid(TextBox1.Text, 12, 1) <> "" Then
                                                                                                For i12 = 1 To Len(TextBox1.Text)
                                                                                                    x12 = Mid(TextBox1.Text, i12, 1)

                                                                                                    If Mid(TextBox1.Text, 13, 1) <> "" Then
                                                                                                        For i13 = 1 To Len(TextBox1.Text)
                                                                                                            x13 = Mid(TextBox1.Text, i13, 1)

                                                                                                            If Mid(TextBox1.Text, 14, 1) <> "" Then
                                                                                                                For i14 = 1 To Len(TextBox1.Text)
                                                                                                                    x14 = Mid(TextBox1.Text, i14, 1)

                                                                                                                    If Mid(TextBox1.Text, 15, 1) <> "" Then
                                                                                                                        For i15 = 1 To Len(TextBox1.Text)
                                                                                                                            x15 = Mid(TextBox1.Text, i15, 1)
                                                                                                                            If Mid(TextBox1.Text, 16, 1) <> "" Then
                                                                                                                                For i16 = 1 To Len(TextBox1.Text)
                                                                                                                                    x16 = Mid(TextBox1.Text, i16, 1)
                                                                                                                                    If Mid(TextBox1.Text, 17, 1) <> "" Then
                                                                                                                                        For i17 = 1 To Len(TextBox1.Text)
                                                                                                                                            x17 = Mid(TextBox1.Text, i17, 1)
                                                                                                                                            If Mid(TextBox1.Text, 18, 1) <> "" Then
                                                                                                                                                For i18 = 1 To Len(TextBox1.Text)
                                                                                                                                                    x18 = Mid(TextBox1.Text, i18, 1)
                                                                                                                                                    If Mid(TextBox1.Text, 19, 1) <> "" Then
                                                                                                                                                        For i19 = 1 To Len(TextBox1.Text)
                                                                                                                                                            x19 = Mid(TextBox1.Text, i19, 1)
                                                                                                                                                            If Mid(TextBox1.Text, 20, 1) <> "" Then
                                                                                                                                                                For i20 = 1 To Len(TextBox1.Text)
                                                                                                                                                                    x20 = Mid(TextBox1.Text, i20, 1)
                                                                                                                                                                    If Mid(TextBox1.Text, 21, 1) <> "" Then
                                                                                                                                                                        For i21 = 1 To Len(TextBox1.Text)
                                                                                                                                                                            x21 = Mid(TextBox1.Text, i21, 1)
                                                                                                                                                                            If Mid(TextBox1.Text, 22, 1) <> "" Then
                                                                                                                                                                                For i22 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                    x22 = Mid(TextBox1.Text, i22, 1)
                                                                                                                                                                                    If Mid(TextBox1.Text, 23, 1) <> "" Then
                                                                                                                                                                                        For i23 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                            x23 = Mid(TextBox1.Text, i23, 1)
                                                                                                                                                                                            If Mid(TextBox1.Text, 24, 1) <> "" Then

                                                                                                                                                                                                For i24 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                                    x24 = Mid(TextBox1.Text, i24, 1)
                                                                                                                                                                                                    If Mid(TextBox1.Text, 25, 1) <> "" Then
                                                                                                                                                                                                        For i25 = 1 To Len(TextBox1.Text)
                                                                                                                                                                                                            x25 = Mid(TextBox1.Text, i25, 1)
                                                                                                                                                                                                            If Mid(TextBox1.Text, 26, 1) <> "" Then
                                                                                                                                                                                                                MsgBox("The lin is big")
                                                                                                                                                                                                            Else
                                                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                                                                                                            End If
                                                                                                                                                                                                        Next
                                                                                                                                                                                                    Else
                                                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                                                                                                    End If
                                                                                                                                                                                                Next

                                                                                                                                                                                            Else
                                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                                                                                                            End If
                                                                                                                                                                                        Next
                                                                                                                                                                                    Else
                                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                                                                                                    End If
                                                                                                                                                                                Next
                                                                                                                                                                            Else
                                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                                                                                            End If
                                                                                                                                                                        Next
                                                                                                                                                                    Else
                                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                                                                                    End If
                                                                                                                                                                Next
                                                                                                                                                            Else
                                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                                                                                            End If
                                                                                                                                                        Next
                                                                                                                                                    Else
                                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                                                                                    End If
                                                                                                                                                Next
                                                                                                                                            Else
                                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                                                                            End If
                                                                                                                                        Next
                                                                                                                                    Else
                                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                                                                    End If
                                                                                                                                Next
                                                                                                                            Else
                                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                                                                            End If
                                                                                                                        Next
                                                                                                                    Else
                                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                                                                    End If
                                                                                                                Next
                                                                                                            Else
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                                                            End If

                                                                                                        Next
                                                                                                    Else
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                                                    End If

                                                                                                Next
                                                                                            Else
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                                                            End If

                                                                                        Next
                                                                                    Else
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                                                    End If

                                                                                Next
                                                                            Else
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                                            End If

                                                                        Next
                                                                    Else
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                                    End If

                                                                Next
                                                            Else
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                                            End If

                                                        Next
                                                    Else
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                                    End If

                                                Next
                                            Else
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                            End If

                                        Next
                                    Else
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4)
                                        'AE.WriteLine(x1 & x2 & x3 & x4)
                                    End If

                                Next
                            Else
                                ListBox1.Items.Add(x1 & x2 & x3)
                                'AE.WriteLine(x1 & x2 & x3)
                            End If

                        Next
                        '=====
                    Else
                        ListBox1.Items.Add(x1 & x2)
                        'AE.WriteLine(x1 & x2)
                    End If

                Next
            Else
                ListBox1.Items.Add(x1)
                'AE.WriteLine(x1)

            End If
        Next
        'AE.Close()
        Button4.Enabled = True


    End Sub

    Sub Ti3()


        Dim Fso = CreateObject("Scripting.FileSystemObject")
        For s = x To g
            '==============================================================    1
            If s = 1 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)

                    ListBox1.Items.Add(x1)
                    'AE.WriteLine(x1)

                Next
                '==============================================================  2
            ElseIf s = 2 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)


                        ListBox1.Items.Add(x1 & x2)
                        'AE.WriteLine(x1 & x2)

                    Next
                Next
                '==============================================================  3
            ElseIf s = 3 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)

                            ListBox1.Items.Add(x1 & x2 & x3)
                            'AE.WriteLine(x1 & x2 & x3)

                        Next
                    Next
                Next
                '==============================================================  4
            ElseIf s = 4 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                ListBox1.Items.Add(x1 & x2 & x3 & x4)
                                'AE.WriteLine(x1 & x2 & x3 & x4)
                            Next
                        Next
                    Next
                Next
                '==============================================================  5
            ElseIf s = 5 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  6
            ElseIf s = 6 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  7
            ElseIf s = 7 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  8
            ElseIf s = 8 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  9
            ElseIf s = 9 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  10
            ElseIf s = 10 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  11
            ElseIf s = 11 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  12
            ElseIf s = 12 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  13
            ElseIf s = 13 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  14
            ElseIf s = 14 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  15
            ElseIf s = 15 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  16
            ElseIf s = 16 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  17
            ElseIf s = 17 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  18
            ElseIf s = 18 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  19
            ElseIf s = 19 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        For a19 = 1 To Len(TextBox1.Text)
                                                                                            x19 = Mid(TextBox1.Text, a19, 1)
                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  20
            ElseIf s = 20 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        For a19 = 1 To Len(TextBox1.Text)
                                                                                            x19 = Mid(TextBox1.Text, a19, 1)
                                                                                            For a20 = 1 To Len(TextBox1.Text)
                                                                                                x20 = Mid(TextBox1.Text, a20, 1)
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  21
            ElseIf s = 21 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)

                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  22
            ElseIf s = 22 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  23
            ElseIf s = 23 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                            'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                        Next

                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  24
            ElseIf s = 24 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            For a24 = 1 To Len(AE3)
                                                                                                                x24 = Mid(AE3, a24, 1)
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                            Next
                                                                                                        Next

                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  25
            ElseIf s = 25 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            For a24 = 1 To Len(AE3)
                                                                                                                x24 = Mid(AE3, a24, 1)
                                                                                                                For a25 = 1 To Len(AE3)
                                                                                                                    x25 = Mid(AE3, a25, 1)
                                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                Next
                                                                                                            Next
                                                                                                        Next
                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            End If





        Next
        'AE.Close()
        Button4.Enabled = True

    End Sub
    Sub Ti4()


        Dim Fso = CreateObject("Scripting.FileSystemObject")
        Dim AE = Fso.CreateTextFile(TextBox4.Text)
        For s = x To g
            '==============================================================    1
            If s = 1 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)

                    ListBox1.Items.Add(x1)
                    AE.WriteLine(x1)

                Next
                '==============================================================  2
            ElseIf s = 2 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)


                        ListBox1.Items.Add(x1 & x2)
                        AE.WriteLine(x1 & x2)

                    Next
                Next
                '==============================================================  3
            ElseIf s = 3 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)

                            ListBox1.Items.Add(x1 & x2 & x3)
                            AE.WriteLine(x1 & x2 & x3)

                        Next
                    Next
                Next
                '==============================================================  4
            ElseIf s = 4 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                ListBox1.Items.Add(x1 & x2 & x3 & x4)
                                AE.WriteLine(x1 & x2 & x3 & x4)
                            Next
                        Next
                    Next
                Next
                '==============================================================  5
            ElseIf s = 5 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5)
                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  6
            ElseIf s = 6 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6)
                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  7
            ElseIf s = 7 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  8
            ElseIf s = 8 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  9
            ElseIf s = 9 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  10
            ElseIf s = 10 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  11
            ElseIf s = 11 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  12
            ElseIf s = 12 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  13
            ElseIf s = 13 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  14
            ElseIf s = 14 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  15
            ElseIf s = 15 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  16
            ElseIf s = 16 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  17
            ElseIf s = 17 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  18
            ElseIf s = 18 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  19
            ElseIf s = 19 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        For a19 = 1 To Len(TextBox1.Text)
                                                                                            x19 = Mid(TextBox1.Text, a19, 1)
                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  20
            ElseIf s = 20 Then
                For a1 = 1 To Len(TextBox1.Text)
                    x1 = Mid(TextBox1.Text, a1, 1)
                    For a2 = 1 To Len(TextBox1.Text)
                        x2 = Mid(TextBox1.Text, a2, 1)
                        For a3 = 1 To Len(TextBox1.Text)
                            x3 = Mid(TextBox1.Text, a3, 1)
                            For a4 = 1 To Len(TextBox1.Text)
                                x4 = Mid(TextBox1.Text, a4, 1)
                                For a5 = 1 To Len(TextBox1.Text)
                                    x5 = Mid(TextBox1.Text, a5, 1)
                                    For a6 = 1 To Len(TextBox1.Text)
                                        x6 = Mid(TextBox1.Text, a6, 1)
                                        For a7 = 1 To Len(TextBox1.Text)
                                            x7 = Mid(TextBox1.Text, a7, 1)
                                            For a8 = 1 To Len(TextBox1.Text)
                                                x8 = Mid(TextBox1.Text, a8, 1)
                                                For a9 = 1 To Len(TextBox1.Text)
                                                    x9 = Mid(TextBox1.Text, a9, 1)
                                                    For a10 = 1 To Len(TextBox1.Text)
                                                        x10 = Mid(TextBox1.Text, a10, 1)
                                                        For a11 = 1 To Len(TextBox1.Text)
                                                            x11 = Mid(TextBox1.Text, a11, 1)
                                                            For a12 = 1 To Len(TextBox1.Text)
                                                                x12 = Mid(TextBox1.Text, a12, 1)
                                                                For a13 = 1 To Len(TextBox1.Text)
                                                                    x13 = Mid(TextBox1.Text, a13, 1)
                                                                    For a14 = 1 To Len(TextBox1.Text)
                                                                        x14 = Mid(TextBox1.Text, a14, 1)
                                                                        For a15 = 1 To Len(TextBox1.Text)
                                                                            x15 = Mid(TextBox1.Text, a15, 1)
                                                                            For a16 = 1 To Len(TextBox1.Text)
                                                                                x16 = Mid(TextBox1.Text, a16, 1)
                                                                                For a17 = 1 To Len(TextBox1.Text)
                                                                                    x17 = Mid(TextBox1.Text, a17, 1)
                                                                                    For a18 = 1 To Len(TextBox1.Text)
                                                                                        x18 = Mid(TextBox1.Text, a18, 1)
                                                                                        For a19 = 1 To Len(TextBox1.Text)
                                                                                            x19 = Mid(TextBox1.Text, a19, 1)
                                                                                            For a20 = 1 To Len(TextBox1.Text)
                                                                                                x20 = Mid(TextBox1.Text, a20, 1)
                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  21
            ElseIf s = 21 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)

                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
                                                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)

                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  22
            ElseIf s = 22 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)
                                                                                                        ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  23
            ElseIf s = 23 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                            AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
                                                                                                        Next

                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  24
            ElseIf s = 24 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            For a24 = 1 To Len(AE3)
                                                                                                                x24 = Mid(AE3, a24, 1)
                                                                                                                ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                                AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
                                                                                                            Next
                                                                                                        Next

                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  25
            ElseIf s = 25 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                For a5 = 1 To Len(AE3)
                                    x5 = Mid(AE3, a5, 1)
                                    For a6 = 1 To Len(AE3)
                                        x6 = Mid(AE3, a6, 1)
                                        For a7 = 1 To Len(AE3)
                                            x7 = Mid(AE3, a7, 1)
                                            For a8 = 1 To Len(AE3)
                                                x8 = Mid(AE3, a8, 1)
                                                For a9 = 1 To Len(AE3)
                                                    x9 = Mid(AE3, a9, 1)
                                                    For a10 = 1 To Len(AE3)
                                                        x10 = Mid(AE3, a10, 1)
                                                        For a11 = 1 To Len(AE3)
                                                            x11 = Mid(AE3, a11, 1)
                                                            For a12 = 1 To Len(AE3)
                                                                x12 = Mid(AE3, a12, 1)
                                                                For a13 = 1 To Len(AE3)
                                                                    x13 = Mid(AE3, a13, 1)
                                                                    For a14 = 1 To Len(AE3)
                                                                        x14 = Mid(AE3, a14, 1)
                                                                        For a15 = 1 To Len(AE3)
                                                                            x15 = Mid(AE3, a15, 1)
                                                                            For a16 = 1 To Len(AE3)
                                                                                x16 = Mid(AE3, a16, 1)
                                                                                For a17 = 1 To Len(AE3)
                                                                                    x17 = Mid(AE3, a17, 1)
                                                                                    For a18 = 1 To Len(AE3)
                                                                                        x18 = Mid(AE3, a18, 1)
                                                                                        For a19 = 1 To Len(AE3)
                                                                                            x19 = Mid(AE3, a19, 1)
                                                                                            For a20 = 1 To Len(AE3)
                                                                                                x20 = Mid(AE3, a20, 1)
                                                                                                For a21 = 1 To Len(AE3)
                                                                                                    x21 = Mid(AE3, a21, 1)
                                                                                                    For a22 = 1 To Len(AE3)
                                                                                                        x22 = Mid(AE3, a22, 1)

                                                                                                        For a23 = 1 To Len(AE3)
                                                                                                            x23 = Mid(AE3, a23, 1)
                                                                                                            For a24 = 1 To Len(AE3)
                                                                                                                x24 = Mid(AE3, a24, 1)
                                                                                                                For a25 = 1 To Len(AE3)
                                                                                                                    x25 = Mid(AE3, a25, 1)
                                                                                                                    ListBox1.Items.Add(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
                                                                                                                Next
                                                                                                            Next
                                                                                                        Next
                                                                                                    Next
                                                                                                Next
                                                                                            Next
                                                                                        Next
                                                                                    Next
                                                                                Next
                                                                            Next
                                                                        Next
                                                                    Next
                                                                Next
                                                            Next
                                                        Next
                                                    Next
                                                Next
                                            Next
                                        Next
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
            End If





        Next
        AE.Close()
        Button4.Enabled = True

    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        Label2.Text = ListBox1.Items.Count
        Label1.Text = Len(TextBox1.Text)
    End Sub

    Private Sub Button1_Click_2(sender As Object, e As EventArgs) Handles Button1.Click
        SaveFileDialog1.ShowDialog()
        TextBox4.Text = SaveFileDialog1.FileName
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ListBox1.Items.Clear()
        If TextBox5.Text = "" Then
            MsgBox("Plase select file")
        Else
            If System.IO.File.Exists(TextBox5.Text) = True Then
                Dim AE As New System.IO.StreamReader(TextBox5.Text)
                Do While AE.Peek() <> -1
                    ListBox1.Items.Add(AE.ReadLine())
                Loop
            Else
                MsgBox("File Does Not Exist")
            End If
        End If
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("amiremad.blogspot.com")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        OpenFileDialog1.ShowDialog()
        TextBox5.Text = OpenFileDialog1.FileName
    End Sub

    Private Sub CrunchD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = My.Resources.Word
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Process.Start("amiremad.blogspot.com")
    End Sub
End Class