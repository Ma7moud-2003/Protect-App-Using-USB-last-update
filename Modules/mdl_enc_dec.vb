Imports System
Module mdl_enc_dec

    ' Encrypt method to perform Caesar Cipher encryption
    Function Encrypt(ByVal plainText As String, ByVal shift As Integer) As String
        Dim cipherText As String = ""
        For Each ch As Char In plainText
            If Char.IsLetter(ch) Then
                Dim offset As Integer
                If Char.IsLower(ch) Then
                    offset = 97 ' ASCII value of 'a'
                Else
                    offset = 65 ' ASCII value of 'A'
                End If

                ' Apply shift and ensure the result stays within bounds (a-z or A-Z)
                Dim shifted As Char = ChrW(((AscW(ch) + shift - offset) Mod 26) + offset)
                cipherText &= shifted
            Else
                cipherText &= ch ' Non-alphabetic characters remain unchanged
            End If
        Next
        Return cipherText
    End Function

    ' Decrypt method to perform Caesar Cipher decryption
    Function Decrypt(ByVal cipherText As String, ByVal shift As Integer) As String
        Return Encrypt(cipherText, 26 - shift) ' Reverse shift to decrypt
    End Function

    ' Main procedure to test the Caesar Cipher
    Sub Main()
        Dim plainText As String = "Hello World"
        Dim shift As Integer = 3

        Console.WriteLine("Original Text: " & plainText)

        ' Encrypt the text
        Dim encryptedText As String = Encrypt(plainText, shift)
        Console.WriteLine("Encrypted Text: " & encryptedText)

        ' Decrypt the text
        Dim decryptedText As String = Decrypt(encryptedText, shift)
        Console.WriteLine("Decrypted Text: " & decryptedText)
    End Sub
End Module

