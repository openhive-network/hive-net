Imports Cryptography.ECDSA
Public Class Cbase58
    Inherits Base58

    Public Shared Function Base58CheckDecode(data As String) As Byte()
        Dim s = Decode(data)
        Dim dec = CutLastBytes(s, CheckSumSizeInBytes)
        Dim checksum = DoubleHash(dec)
        For i = 0 To CheckSumSizeInBytes - 1
            If checksum(i) <> s(s.Length - CheckSumSizeInBytes + i) Then
                Throw New ArithmeticException("Invalide data")
            End If
        Next
        Return CutFirstBytes(dec, 1)
    End Function

    Public Shared Function Base58CheckEncode(version As Byte, data As Byte()) As String
        Dim s = AddFirstBytes(data, 1)
        s(0) = version
        Dim checksum = DoubleHash(s)
        s = AddLastBytes(s, CheckSumSizeInBytes)
        Array.Copy(checksum, 0, s, s.Length - CheckSumSizeInBytes, CheckSumSizeInBytes)
        Return Encode(s)
    End Function
    Public Shared Function DecodePrivateWif(data As String) As Byte()
        If data.All(Function(x) Hexdigits.Contains(x)) Then
            Return Hex.HexToBytes(data)
        End If

        Select Case data(0)
            Case "5", "6"
                Return Base58CheckDecode(data)
            Case "K", "L"
                Return CutLastBytes(Base58CheckDecode(data), 1)
            Case Else
                Throw New NotImplementedException
        End Select
    End Function



    'Public Static String EncodePrivateWif(Byte[] source)
    '    {
    '        Return Base58CheckEncode(0x80, source);
    '    }

    Public Shared Function DecodePublicWif(publicKey As String, prefix As String) As Byte()
        If Not publicKey.StartsWith(prefix) Then
            Throw New FormatException
        End If

        Dim encoded = publicKey.Substring(prefix.Length)
        Dim s = Decode(encoded)
        Dim decoded = RemoveCheckSum(s)

        Dim hash = Ripemd160Manager.GetHash(decoded)
        Dim newChecksum = BitConverter.ToInt32(hash, 0)
        Dim checksum = BitConverter.ToInt32(s, s.Length - CheckSumSizeInBytes)
        If checksum <> newChecksum Then
            Throw New ArithmeticException(NameOf(checksum))
        End If

        Return decoded
    End Function

    '    Public Static String EncodePublicWif(Byte[] publicKey, String prefix)
    '    {
    '        var checksum = Ripemd160Manager.GetHash(publicKey);
    '        var s = AddLastBytes(publicKey, CheckSumSizeInBytes);
    '        Array.Copy(checksum, 0, s, s.Length - CheckSumSizeInBytes, CheckSumSizeInBytes);
    '        var pubdata = Encode(s);
    '        Return prefix + pubdata;
    '    }



    'Public Static String GetSubWif(String name, String password, String role)
    '    {
    '        var seed = name + role + password;
    '        seed = Regex.Replace(seed, @"\s+", " ");
    '        var brainKey = Encoding.ASCII.GetBytes(seed);
    '        var hashSha256 = Sha256Manager.GetHash(brainKey);
    '        Return EncodePrivateWif(hashSha256);
    '    }
    '}
End Class
