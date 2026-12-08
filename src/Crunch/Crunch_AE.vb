Imports System.Windows.Forms

Module Crunch_AE
    Dim AE3, link, x1, x2, x3, x4, x5, x6, x7, x8, x9, x10, x11, x12, x13, x14, x15, x16, x17, x18, x19, x20, x21, x22, x23, x24, x25, x26, x27, x28, x29, x30, x31, x32, x33, x34, x35, x36, x37, x38, x39, x40, x41, x42, x43, x44, x45, x46, x47, x48, x49, x50, x51, x52, x53, x54, x55, x56, x57, x58, x59, x60 As String
    Dim AE
    Dim s, x, g, Sa As Integer
    Sub ReadNotWrite()

        For s = x To g
            '==============================================================    1
            If s = 1 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)

                    Console.WriteLine(x1)
                    'AE.WriteLine(x1)

                Next
                '==============================================================  2
            ElseIf s = 2 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)


                        Console.WriteLine(x1 & x2)
                        'AE.WriteLine(x1 & x2)

                    Next
                Next
                '==============================================================  3
            ElseIf s = 3 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)

                            Console.WriteLine(x1 & x2 & x3)
                            'AE.WriteLine(x1 & x2 & x3)

                        Next
                    Next
                Next
                '==============================================================  4
            ElseIf s = 4 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                Console.WriteLine(x1 & x2 & x3 & x4)
                                'AE.WriteLine(x1 & x2 & x3 & x4)
                            Next
                        Next
                    Next
                Next
                '==============================================================  5
            ElseIf s = 5 Then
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
                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5)
                                    'AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  6
            ElseIf s = 6 Then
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
                                        Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                        'AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  7
            ElseIf s = 7 Then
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
                                            Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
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
                                                Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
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
                                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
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
                                                        Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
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
                                                            Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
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
                                                                Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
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
                                                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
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
                                                                        Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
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
                                                                            Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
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
                                                                                Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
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
                                                                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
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
                                                                                        Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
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
                                                                                            Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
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
                                                                                                Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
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
                                                                                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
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
                                                                                                        Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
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
                                                                                                            Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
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
                                                                                                                Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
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
                                                                                                                    Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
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
    End Sub
    Sub WriteNotRead()
        Dim Fso = CreateObject("Scripting.FileSystemObject")
        Dim AE = Fso.CreateTextFile(link)
        For s = x To g
            '==============================================================    1
            If s = 1 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)

                    'Console.WriteLine(x1)
                    AE.WriteLine(x1)

                Next
                '==============================================================  2
            ElseIf s = 2 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)


                        'Console.WriteLine(x1 & x2)
                        AE.WriteLine(x1 & x2)

                    Next
                Next
                '==============================================================  3
            ElseIf s = 3 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)

                            'Console.WriteLine(x1 & x2 & x3)
                            AE.WriteLine(x1 & x2 & x3)

                        Next
                    Next
                Next
                '==============================================================  4
            ElseIf s = 4 Then
                For a1 = 1 To Len(AE3)
                    x1 = Mid(AE3, a1, 1)
                    For a2 = 1 To Len(AE3)
                        x2 = Mid(AE3, a2, 1)
                        For a3 = 1 To Len(AE3)
                            x3 = Mid(AE3, a3, 1)
                            For a4 = 1 To Len(AE3)
                                x4 = Mid(AE3, a4, 1)
                                'Console.WriteLine(x1 & x2 & x3 & x4)
                                AE.WriteLine(x1 & x2 & x3 & x4)
                            Next
                        Next
                    Next
                Next
                '==============================================================  5
            ElseIf s = 5 Then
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
                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5)
                                    AE.WriteLine(x1 & x2 & x3 & x4 & x5)
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  6
            ElseIf s = 6 Then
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
                                        'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                        AE.WriteLine(x1 & x2 & x3 & x4 & x5 & x6)
                                    Next
                                Next
                            Next
                        Next
                    Next
                Next
                '==============================================================  7
            ElseIf s = 7 Then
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
                                            'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7)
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
                                                'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8)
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
                                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9)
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
                                                        'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10)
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
                                                            'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11)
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
                                                                'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12)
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
                                                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13)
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
                                                                        'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14)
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
                                                                            'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15)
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
                                                                                'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16)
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
                                                                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17)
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
                                                                                        'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18)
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
                                                                                            'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19)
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
                                                                                                'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20)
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
                                                                                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21)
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
                                                                                                        'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22)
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
                                                                                                            'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23)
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
                                                                                                                'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24)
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
                                                                                                                    'Console.WriteLine(x1 & x2 & x3 & x4 & x5 & x6 & x7 & x8 & x9 & x10 & x11 & x12 & x13 & x14 & x15 & x16 & x17 & x18 & x19 & x20 & x21 & x22 & x23 & x24 & x25)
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
        AE.close()
    End Sub
    Sub Main()
        'If Today.Year <= 2016 Then
        '    If Today.Month <= 4 Then
        '        If Today.Day <= 2 Then
        '            MessageBox.Show("Please Check the date and time in your computer", "", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
        '            End
        '        End If
        '    End If
        'End If

        'If Today.Year >= 2016 Then
        '    If Today.Month >= 5 Then
        '        If Today.Day >= 1 Then
        '            MessageBox.Show("Copy Of the program is Very old ask the developer to get a new version" & vbLf & "Ask the developer   (www.AmirEmad99.ml)", "Copy is old", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1)
        '            Process.Start("http://www.amiremad.blogspot.com")
        '            End
        '        End If
        '    End If
        'End If


        Dim cmdArgs() As String = Environment.GetCommandLineArgs()
        Sa = cmdArgs.Length

        If Sa > 1 Then
            If UCase(cmdArgs(1)) = "INSTALL" Then
                ' كان اسم الملف يصبح crunch.exe.exe فيفشل النسخ، وكان المسار يُضاف للنظام مع كل تثبيت
                Dim SS As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) & "\AEData\Crunch_bin"
                Dim selfPath As String = Process.GetCurrentProcess().MainModule.FileName
                Dim target As String = SS & "\crunch.exe"
                My.Computer.FileSystem.CreateDirectory(SS)
                My.Computer.FileSystem.CopyFile(selfPath, target, True)

                Dim PathVal As String = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.User)
                If PathVal Is Nothing Then PathVal = ""
                If Not (";" & PathVal & ";").ToLower().Contains(";" & SS.ToLower() & "\;") Then
                    Environment.SetEnvironmentVariable("Path", PathVal.TrimEnd(";"c) & ";" & SS & "\", EnvironmentVariableTarget.User)
                End If
                Console.WriteLine("Install finished. Open a new command window and type: crunch")

            ElseIf UCase(cmdArgs(1)) = "AE" Then
                Process.Start("www.amiremad.blogspot.com")

            ElseIf UCase(cmdArgs(1)) = "-D" Then
                Dim Form1 As New CrunchD
                Form1.ShowDialog()

            End If
        End If

        If Sa > 1 Then
            If UCase(cmdArgs(1)) = "-Q" Then

                Console.Write("Len : ")
                x = Console.ReadLine()

                Console.Write("to len : ")
                g = Console.ReadLine()

                Console.Write("Enter Key : ")
                AE3 = Console.ReadLine()

                Console.Write("Save location : ")
                link = Console.ReadLine()
            ElseIf Sa > 3 Then
                ' crunch <min> <max> <characters> [-o <file>]
                If Not Integer.TryParse(cmdArgs(1), x) Or Not Integer.TryParse(cmdArgs(2), g) Then
                    Console.WriteLine("min and max must be numbers. Example: crunch 2 3 abc")
                    Return
                End If
                AE3 = cmdArgs(3)
                If Sa > 5 Then
                    link = cmdArgs(5)
                Else
                    link = ""
                End If
            ElseIf UCase(cmdArgs(1)) <> "INSTALL" And UCase(cmdArgs(1)) <> "AE" And UCase(cmdArgs(1)) <> "-D" Then
                Console.WriteLine("Usage: crunch <min> <max> <characters> [-o <file>]   (example: crunch 2 3 abc)")
                Return
            End If

            If x < 1 Or g > 25 Or x > g Then
                If x <> 0 Or g <> 0 Then Console.WriteLine("Lengths must be from 1 to 25, and min must not be bigger than max")
            ElseIf AE3 <> "" Then
                If (link.Trim) = "" Then

                    ReadNotWrite()

                    '=================================
                Else     '  Else
                    '==================================

                    WriteNotRead()


                    Console.Write("Done. Press Esc to exit")
AE:
                    If Console.ReadKey(True).Key.ToString() = "Escape" Then
                        End
                    Else
                        GoTo AE
                    End If
                End If


            End If
        Else
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                              _      _____                       ")
            Console.WriteLine("                             / \    | ____|                      ")
            Console.WriteLine("                            / _ \   |  _|                        ")
            Console.WriteLine("                           / ___ \  | |___                       ")
            Console.WriteLine("                          /_/   \_\ |_____|                      ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                     Ameer Imad Abdul Sattar                     ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")
            Console.WriteLine("                                                                 ")

            Console.Write("crunch version 1.1 for Windows  -  by Ameer Imad Abdul Sattar (AE)" & vbLf & vbLf & "For Install : Crunch install" & vbLf & "For use : crunch -Q                    *step by step*" & vbLf & "     Or : crunch -D                    *graphic window*" & vbLf & "     Or : crunch <min> <max> <characters> [-o <file>]" & vbLf & "For Developer : crunch AE                    " & vbLf & vbLf & vbLf & "Crunch can create a wordlist based on criteria you specify.  The output from crunch can be sent to the screen, file, or to another program." & vbLf & "This is a tool of the crunch in Linux" & vbLf & vbLf)

        End If
    End Sub

End Module
