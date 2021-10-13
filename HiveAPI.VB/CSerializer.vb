Imports System.IO
Imports System.Text
Imports System.Reflection

Public Class CSerializer
    Public Function Serialize(obj As Object) As Byte()

        Using oStream As New MemoryStream()
            Serialize(oStream, obj)
            Return oStream.ToArray()
        End Using
    End Function

    Public Sub Serialize(oStream As MemoryStream, obj As Object)
        Dim oType = obj.GetType()
        If Not oType.ReflectedType Is Nothing AndAlso oType.ReflectedType.Name = "COperations" Then
            WriteVarint32(oStream, obj.opid)
        End If
        If oType.Namespace = "System" Then
            AddToStream(oStream, obj)
        Else
            Dim oFields = If(oType.Name = "KeyValuePair`2", oType.GetTypeInfo.DeclaredFields, oType.GetFields())
            For Each oField In oFields
                If Not (oType.Name = "CTransaction" AndAlso (oField.Name = "signatures" Or oField.Name = "txid")) Then
                    If oField.FieldType.Namespace = "System.Collections.Generic" And oField.GetValue(obj) Is Nothing Then
                        WriteVarint32(oStream, 0)
                    Else
                        If Attribute.IsDefined(oField, GetType(OptionalField)) Then
                            If oField.GetValue(obj) Is Nothing Then
                                oStream.WriteByte(0)
                                Continue For
                            Else
                                oStream.WriteByte(1)
                            End If
                        End If
                        If oField.GetValue(obj) Is Nothing Then
                            Throw New ArgumentNullException(oField.Name)
                        End If
                        AddToStream(oStream, oField.GetValue(obj))
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub WriteVarint32(oStream As MemoryStream, n As UInt32)
        While n >= &H80
            oStream.WriteByte(Convert.ToByte(&H80 Or (n And &H7F)))
            n = n >> 7
        End While
        oStream.WriteByte(Convert.ToByte(n))
    End Sub

    Public Sub AddToStream(oStream As MemoryStream, obj As Object)
        If obj Is Nothing Then Return
        Select Case True
            Case TypeOf obj Is Boolean
                oStream.WriteByte(If(obj, 1, 0))
            Case TypeOf obj Is Byte
                oStream.WriteByte(obj)
            Case TypeOf obj Is Int16
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is UInt16
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is Int32
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is UInt32
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is Int64
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is UInt64
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is Single
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is Double
                Dim buf = BitConverter.GetBytes(obj)
                oStream.Write(buf, 0, buf.Length)
            Case TypeOf obj Is Byte()
                oStream.Write(obj, 0, obj.Length)

            Case TypeOf obj Is String
                If String.IsNullOrEmpty(obj) Then
                    oStream.WriteByte(0)
                    Return
                End If
                Dim buf = Encoding.UTF8.GetBytes(obj)
                Dim len = Convert.ToUInt32(buf.Length)
                WriteVarint32(oStream, len)
                oStream.Write(buf, 0, len)

            Case TypeOf obj Is Date
                Dim buf = BitConverter.GetBytes(Convert.ToUInt32(obj.Ticks / 10000000 - 62135596800)) '01.01.1970
                oStream.Write(buf, 0, buf.Length)

            Case TypeOf obj Is Asset
                Dim precision = obj.GetPrecision()
                Dim buf = BitConverter.GetBytes(Convert.ToUInt64(Math.Round(obj.amount * Math.Pow(10, precision))))
                oStream.Write(buf, 0, buf.Length)
                oStream.WriteByte(Convert.ToByte(precision))
                ' Convert HIVE & HBD to STEEM & SBD because the blockchain serialization is still based on STEEM & SBD
                Dim strSymbol = If(obj.symbol = "HIVE", "STEEM", If(obj.symbol = "HBD", "SBD", obj.symbol))
                For i = 0 To 6
                    oStream.WriteByte(If(i < strSymbol.length, Asc(strSymbol(i)), 0))
                Next

            Case TypeOf obj Is PublicKey
                If obj Is Nothing OrElse obj.key = "STM1111111111111111111111111111111114T1Anm" Then
                    Dim buf(33) As Byte
                    oStream.Write(buf, 0, 33)
                Else
                    Dim buf = obj.Decode()
                    oStream.Write(buf, 0, buf.Length)
                End If

            Case TypeOf obj Is Object()
                WriteVarint32(oStream, obj.Length)
                If obj.Length = 0 Then Return
                For Each item In obj
                    Serialize(oStream, item)
                Next

            Case TypeOf obj Is Dictionary(Of PublicKey, UInt16), TypeOf obj Is Dictionary(Of String, UInt16)
                WriteVarint32(oStream, obj.count)
                If obj.count = 0 Then Return
                For Each item In obj
                    Serialize(oStream, item)
                Next

            Case TypeOf obj Is Object
                Serialize(oStream, obj)

            Case Else
                Throw New NotImplementedException
        End Select
    End Sub
End Class

