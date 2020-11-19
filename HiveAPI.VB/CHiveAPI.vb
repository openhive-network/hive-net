Imports System.Net.Http
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class CHiveAPI

#Region "Variables"
    Private m_oHttpClient As HttpClient
    Private m_strURL As String
#End Region

#Region "Constructors"
    Sub New(oHttpClient As HttpClient, strURL As String)
        m_oHttpClient = oHttpClient
        m_strURL = strURL
    End Sub
#End Region

#Region "Private methods"
    Private Async Function Post(strMethod As String, Optional arrParams As ArrayList = Nothing) As Task(Of String)
        Dim strResult As String = String.Empty
        Dim arrRequest As New Hashtable

        arrRequest("id") = 1
        arrRequest("jsonrpc") = "2.0"
        arrRequest("method") = strMethod
        If Not arrParams Is Nothing Then
            If arrParams.Count = 1 AndAlso TypeOf arrParams.Item(0) Is Hashtable Then
                arrRequest("params") = arrParams(0)
            Else
                arrRequest("params") = arrParams
            End If
        End If

        Dim strJson As String = JsonConvert.SerializeObject(arrRequest)
        Using oResponse = Await m_oHttpClient.PostAsync(m_strURL, New StringContent(strJson, System.Text.Encoding.UTF8, "application/json"))
            oResponse.EnsureSuccessStatusCode()
            strResult = Await oResponse.Content.ReadAsStringAsync()
        End Using

        Return strResult
    End Function
    Private Function SendRequest(strMethod As String, Optional aParams As ArrayList = Nothing) As String
        Using t As Task(Of String) = Post(strMethod, aParams)
            t.Wait()
            Return t.Result
        End Using
    End Function
    Private Function ProcessResult(obj As Object) As Object
        Const STR_RESULT As String = "result"
        Const STR_ERROR As String = "error"

        If Not obj.item(STR_RESULT) Is Nothing Then
            Return obj.item(STR_RESULT)
        End If
        If Not obj.item(STR_ERROR) Is Nothing Then
            Throw New Exception(obj.item(STR_ERROR).ToString)
        End If
        Throw New Exception("Unexpected result format")
    End Function
#End Region

#Region "Protected methods"
    Protected Sub call_api_sub(strMethod As String)
        SendRequest(strMethod)
    End Sub
    Protected Sub call_api_sub(strMethod As String, arrParams As ArrayList)
        SendRequest(strMethod, arrParams)
    End Sub
    Protected Function call_api(strMethod As String) As JObject
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod)))
    End Function
    Protected Function call_api(strMethod As String, arrParams As ArrayList) As JObject
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod, arrParams)))
    End Function
    Protected Function call_api_array(strMethod As String, arrParams As ArrayList) As JArray
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod, arrParams)))
    End Function
    Protected Function call_api_array(strMethod As String) As JArray
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod)))
    End Function
    Protected Function call_api_value(strMethod As String) As JValue
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod)))
    End Function
    Protected Function call_api_value(strMethod As String, arrParams As ArrayList) As JValue
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod, arrParams)))
    End Function
    Protected Function call_api_token(strMethod As String, arrParams As ArrayList) As JToken
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod, arrParams)))
    End Function
    Protected Function call_api_token(strMethod As String) As JToken
        Return ProcessResult(JsonConvert.DeserializeObject(SendRequest(strMethod)))
    End Function
#End Region
End Class
