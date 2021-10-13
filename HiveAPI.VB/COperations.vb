Imports System.Globalization

Imports Cryptography.ECDSA
Imports Newtonsoft.Json

<AttributeUsage(AttributeTargets.Field)>
Public Class OptionalField
    Inherits Attribute
End Class

Public Class AssetJsonConverter
    Inherits JsonConverter
    Public Overrides Sub WriteJson(writer As JsonWriter, value As Object, serializer As JsonSerializer)
        writer.WriteValue(value.ToString())
    End Sub
    Public Overrides Function ReadJson(reader As JsonReader, objectType As Type, existingValue As Object, serializer As JsonSerializer) As Object
        Throw New NotImplementedException()
    End Function

    Public Overrides Function CanConvert(objectType As Type) As Boolean
        Throw New NotImplementedException()
    End Function
End Class

<JsonConverter(GetType(AssetJsonConverter))> Public Class Asset
    Public amount As Decimal
    Public symbol As String

    Private Function CheckSymbol(strSymbol As String) As String
        If String.IsNullOrEmpty(amount) Then
            Throw New Exception("Invalid asset amount (null or empty)")
        Else
        End If
        If String.IsNullOrEmpty(strSymbol) Or Not {"HIVE", "HBD", "TESTS", "TBD", "VESTS"}.Contains(strSymbol) Then
            Throw New Exception(String.Format("Invalid asset symbol: {0}", strSymbol))
        End If
        Return strSymbol
    End Function

    Public Sub New(amount As Decimal, symbol As String)
        Me.amount = amount
        Me.symbol = CheckSymbol(symbol)
    End Sub

    Public Sub New(str As String)
        Dim astr() As String = str.Split(" ")
        If astr.Length < 2 Then
            Throw New Exception("Invalid asset string")
        End If
        If String.IsNullOrEmpty(astr(0)) Then
            Throw New Exception("Invalid asset amount (null or empty)")
        End If
        amount = Decimal.Parse(astr(0), CultureInfo.InvariantCulture)
        symbol = CheckSymbol(astr(1))
    End Sub

    Public Function GetPrecision() As Integer
        Return IIf({"HIVE", "HBD", "TESTS", "TBD"}.Contains(symbol), 3, 6)
    End Function

    Public Overrides Function ToString() As String
        Return String.Format(CultureInfo.InvariantCulture, "{0:0." + New String("0", GetPrecision) + "} {1}", amount, symbol)
    End Function
End Class

Public Class PublicKeyJsonConverter
    Inherits JsonConverter
    Public Overrides Sub WriteJson(writer As JsonWriter, value As Object, serializer As JsonSerializer)
        writer.WriteValue(value.ToString())
    End Sub
    Public Overrides Function ReadJson(reader As JsonReader, objectType As Type, existingValue As Object, serializer As JsonSerializer) As Object
        Dim s As String = reader.Value
        Return New PublicKey(s)
    End Function
    Public Overrides Function CanConvert(objectType As Type) As Boolean
        Throw New NotImplementedException()
    End Function
End Class
<JsonConverter(GetType(PublicKeyJsonConverter))> Public Class PublicKey
    Public key As String
    Public Sub New(strKey As String)
        key = strKey
    End Sub
    Public Overrides Function ToString() As String
        Return key
    End Function
    Public Function Decode() As Byte()
        Return Base58.RemoveCheckSum(Base58.Decode(key.Substring(3)))
    End Function
End Class

Public Class Price
    Public base As Asset
    Public quote As Asset
End Class

Public Class AccountAuthsJsonConverter
    Inherits JsonConverter
    Public Overrides Sub WriteJson(writer As JsonWriter, value As Object, serializer As JsonSerializer)
        Dim auths = DirectCast(value, Dictionary(Of String, UInt16))
        With writer
            .WriteStartArray()
            For Each auth In auths
                .WriteStartArray()
                .WriteValue(auth.Key)
                .WriteValue(auth.Value)
                .WriteEndArray()
            Next
            .WriteEndArray()
        End With
    End Sub
    Public Overrides Function ReadJson(reader As JsonReader, objectType As Type, existingValue As Object, serializer As JsonSerializer) As Object
        Throw New NotImplementedException()
    End Function
    Public Overrides Function CanConvert(objectType As Type) As Boolean
        Throw New NotImplementedException()
    End Function
End Class

Public Class KeyAuthsJsonConverter
    Inherits JsonConverter
    Public Overrides Sub WriteJson(writer As JsonWriter, value As Object, serializer As JsonSerializer)
        Dim auths = DirectCast(value, Dictionary(Of PublicKey, UInt16))
        With writer
            .WriteStartArray()
            For Each auth In auths
                .WriteStartArray()
                .WriteValue(auth.Key.ToString)
                .WriteValue(auth.Value)
                .WriteEndArray()
            Next
            .WriteEndArray()
        End With
    End Sub
    Public Overrides Function ReadJson(reader As JsonReader, objectType As Type, existingValue As Object, serializer As JsonSerializer) As Object
        Throw New NotImplementedException()
    End Function
    Public Overrides Function CanConvert(objectType As Type) As Boolean
        Throw New NotImplementedException()
    End Function
End Class

Public Class Authority
    Public weight_threshold As UInt32
    <JsonConverter(GetType(AccountAuthsJsonConverter))> Public account_auths As New Dictionary(Of String, UInt16)
    <JsonConverter(GetType(KeyAuthsJsonConverter))> Public key_auths As New Dictionary(Of PublicKey, UInt16)
End Class

Public Class ChainProperties
    Public account_creation_fee As Asset
    Public maximum_block_size As UInt32
    Public hbd_interest_rate As UInt16
End Class

Public Class WitnessProperties
    Public account_creation_fee As Asset
    Public account_subsidy_budget As UInt32
    Public account_subsidy_decay As UInt32
    Public maximum_block_size As UInt32
    Public hbd_interest_rate As UInt16
    Public hbd_exchange_rate As Price
    Public url As String
    Public new_signing_key As PublicKey
End Class
Public Class COperations
    Public Class vote
        Public Shared ReadOnly Property opid As Integer = 0
        Public voter As String
        Public author As String
        Public permlink As String
        Public weight As Int16
    End Class
    Public Class comment
        Public Shared ReadOnly Property opid As Integer = 1
        Public parent_author As String
        Public parent_permlink As String
        Public author As String
        Public permlink As String
        Public title As String
        Public body As String
        Public json_metadata As String
    End Class
    Public Class transfer
        Public Shared ReadOnly Property opid As Integer = 2
        Public [from] As String
        Public [to] As String
        Public amount As Asset
        Public memo As String
    End Class
    Public Class transfer_to_vesting
        Public Shared ReadOnly Property opid As Integer = 3
        Public [from] As String
        Public [to] As String
        Public amount As Asset
    End Class
    Public Class withdraw_vesting
        Public Shared ReadOnly Property opid As Integer = 4
        Public account As String
        Public vesting_shares As Asset
    End Class
    Public Class limit_order_create
        Public Shared ReadOnly Property opid As Integer = 5
        Public owner As String
        Public orderid As UInt32
        Public amount_to_sell As Asset
        Public min_to_receive As Asset
        Public fill_or_kill As Boolean
        Public expiration As Date
    End Class
    Public Class limit_order_cancel
        Public Shared ReadOnly Property opid As Integer = 6
        Public owner As String
        Public orderid As UInt32
    End Class
    Public Class feed_publish
        Public Shared ReadOnly Property opid As Integer = 7
        Public publisher As String
        Public exchange_rate As Price
    End Class
    Public Class convert
        Public Shared ReadOnly Property opid As Integer = 8
        Public owner As String
        Public requestid As UInt32
        Public amount As Asset
    End Class
    Public Class account_create
        Public Shared ReadOnly Property opid As Integer = 9
        Public fee As Asset
        Public creator As String
        Public new_account_name As String
        Public owner As Authority
        Public active As Authority
        Public posting As Authority
        Public memo_key As PublicKey
        Public json_metadata As String
    End Class
    Public Class account_update
        Public Shared ReadOnly Property opid As Integer = 10
        Public account As String
        <OptionalField> Public owner As Authority
        <OptionalField> Public active As Authority
        <OptionalField> Public posting As Authority
        Public memo_key As PublicKey
        Public json_metadata As String
    End Class
    Public Class witness_update
        Public Shared ReadOnly Property opid As Integer = 11
        Public owner As String
        Public url As String
        Public block_signing_key As PublicKey
        Public props As ChainProperties
        Public fee As Asset
    End Class
    Public Class account_witness_vote
        Public Shared ReadOnly Property opid As Integer = 12
        Public account As String
        Public witness As String
        Public approve As Boolean
    End Class
    Public Class account_witness_proxy
        Public Shared ReadOnly Property opid As Integer = 13
        Public account As String
        Public proxy As String
    End Class
    ' pow_operation (id=14) has been deprecated
    Public Class custom
        Public Shared ReadOnly Property opid As Integer = 15
        Public required_auths As String()
        Public id As UInt16
        Public data As Byte()
    End Class
    ' report_over_production_operation (id=16) has been deprecated
    Public Class delete_comment
        Public Shared ReadOnly Property opid As Integer = 17
        Public author As String
        Public permlink As String
    End Class
    Public Class custom_json
        Public Shared ReadOnly Property opid As Integer = 18
        Public required_auths As String()
        Public required_posting_auths As String()
        Public id As String
        Public json As String
    End Class
    Public Class comment_options
        Public Shared ReadOnly Property opid As Integer = 19
        Public author As String
        Public permlink As String
        Public max_accepted_payout As Asset
        Public percent_hbd As UInt16
        Public allow_votes As Boolean
        Public allow_curation_rewards As Boolean
        Public extensions As Object() = {}

    End Class
    Public Class set_withdraw_vesting_route
        Public Shared ReadOnly Property opid As Integer = 20
        Public from_account As String
        Public to_account As String
        Public percent As UInt16
        Public auto_vest As Boolean
    End Class
    Public Class limit_order_create2
        Public Shared ReadOnly Property opid As Integer = 21
        Public owner As String
        Public orderid As UInt32
        Public amount_to_sell As Asset
        Public fill_or_kill As Boolean
        Public exchange_rate As Price
        Public expiration As Date
    End Class
    Public Class claim_account
        Public Shared ReadOnly Property opid As Integer = 22
        Public creator As String
        Public fee As Asset
        Public extensions As Object() = {}
    End Class
    Public Class create_claimed_account
        Public Shared ReadOnly Property opid As Integer = 23
        Public creator As String
        Public new_account_name As String
        Public owner As Authority
        Public active As Authority
        Public posting As Authority
        Public memo_key As PublicKey
        Public json_metadata As String
        Public extensions As Object() = {}
    End Class
    Public Class request_account_recovery
        Public Shared ReadOnly Property opid As Integer = 24
        Public recovery_account As String
        Public account_to_recover As String
        Public new_owner_authority As Authority
        Public extensions As Object() = {}
    End Class
    Public Class recover_account
        Public Shared ReadOnly Property opid As Integer = 25
        Public account_to_recover As String
        Public new_owner_authority As Authority
        Public recent_owner_authority As Authority
        Public extensions As Object() = {}
    End Class
    Public Class change_recovery_account
        Public Shared ReadOnly Property opid As Integer = 26
        Public account_to_recover As String
        Public new_recovery_account As String
        Public extensions As Object() = {}
    End Class
    Public Class escrow_transfer
        Public Shared ReadOnly Property opid As Integer = 27
        Public [from] As String
        Public [to] As String
        Public agent As String
        Public escrow_id As UInt32
        Public hbd_amount As Asset
        Public hive_amount As Asset
        Public fee As Asset
        Public ratification_deadline As Date
        Public escrow_expiration As Date
        Public json_meta As String
    End Class
    Public Class escrow_dispute
        Public Shared ReadOnly Property opid As Integer = 28
        Public [from] As String
        Public [to] As String
        Public agent As String
        Public who As String
        Public escrow_id As UInt32
    End Class
    Public Class escrow_release
        Public Shared ReadOnly Property opid As Integer = 29
        Public [from] As String
        Public [to] As String
        Public agent As String
        Public who As String
        Public receiver As String
        Public escrow_id As UInt32
        Public hbd_amount As Asset
        Public hive_amount As Asset
    End Class
    ' pow2_operation (id=30) has been deprecated
    Public Class escrow_approve
        Public Shared ReadOnly Property opid As Integer = 31
        Public [from] As String
        Public [to] As String
        Public agent As String
        Public who As String
        Public escrow_id As UInt32
        Public approve As Boolean
    End Class
    Public Class transfer_to_savings
        Public Shared ReadOnly Property opid As Integer = 32
        Public [from] As String
        Public [to] As String
        Public amount As Asset
        Public memo As String
    End Class
    Public Class transfer_from_savings
        Public Shared ReadOnly Property opid As Integer = 33
        Public [from] As String
        Public request_id As UInt32
        Public [to] As String
        Public amount As Asset
        Public memo As String
    End Class
    Public Class cancel_transfer_from_savings
        Public Shared ReadOnly Property opid As Integer = 34
        Public [from] As String
        Public request_id As UInt32
    End Class
    Public Class custom_binary
        Public Shared ReadOnly Property opid As Integer = 35
        Public required_owner_auths As String()
        Public required_active_auths As String()
        Public required_posting_auths As String()
        Public required_auths As Authority()
        Public id As String
        Public data As Byte()
    End Class
    Public Class decline_voting_rights
        Public Shared ReadOnly Property opid As Integer = 36
        Public account As String
        Public decline As Boolean
    End Class
    Public Class reset_account
        Public Shared ReadOnly Property opid As Integer = 37
        Public reset_account As String
        Public account_to_reset As String
        Public new_owner_authority As Authority
    End Class
    Public Class set_reset_account
        Public Shared ReadOnly Property opid As Integer = 38
        Public account As String
        Public current_reset_account As String
        Public reset_account As String
    End Class
    Public Class claim_reward_balance
        Public Shared ReadOnly Property opid As Integer = 39
        Public account As String
        Public reward_hive As Asset
        Public reward_hbd As Asset
        Public reward_vests As Asset
    End Class
    Public Class delegate_vesting_shares
        Public Shared ReadOnly Property opid As Integer = 40
        Public delegator As String
        Public delegatee As String
        Public vesting_shares As Asset
    End Class
    Public Class account_create_with_delegation
        Public Shared ReadOnly Property opid As Integer = 41

        Public fee As Asset
        Public delegation As Asset
        Public creator As String
        Public new_account_name As String
        Public owner As Authority
        Public active As Authority
        Public posting As Authority
        Public memo_key As PublicKey
        Public json_metadata As String
        Public extensions As Object() = {}
    End Class
    Public Class witness_set_properties
        Public Shared ReadOnly Property opid As Integer = 42
        Public owner As String
        Public props As WitnessProperties
        Public extensions As Object() = {}
    End Class
    Public Class account_update2
        Public Shared ReadOnly Property opid As Integer = 43
        Public account As String
        <OptionalField> Public owner As Authority
        <OptionalField> Public active As Authority
        <OptionalField> Public posting As Authority
        <OptionalField> Public memo_key As PublicKey
        Public json_metadata As String
        Public posting_json_metadata As String
        Public extensions As Object() = {}
    End Class
    Public Class create_proposal
        Public Shared ReadOnly Property opid As Integer = 44
        Public creator As String
        Public receiver As String
        Public start_date As Date
        Public end_date As Date
        Public daily_pay As Asset
        Public subject As String
        Public permlink As String
        Public extensions As Object() = {}
    End Class
    Public Class update_proposal_votes
        Public Shared ReadOnly Property opid As Integer = 45
        Public voter As String
        Public proposal_ids As Int64()
        Public approve As Boolean
        Public extensions As Object() = {}
    End Class
    Public Class remove_proposal
        Public Shared ReadOnly Property opid As Integer = 46
        Public proposal_owner As String
        Public proposal_ids As Int64()
        Public extensions As Object() = {}
    End Class
    Public Class update_proposal
        Public Shared ReadOnly Property opid As Integer = 47
        Public proposal_id As UInt64
        Public creator As String
        Public daily_pay As Asset
        Public subject As String
        Public permlink As String
        Public extensions As Object() = {}
    End Class
    Public Class collateralized_convert
        Public Shared ReadOnly Property opid As Integer = 48
        Public owner As String
        Public requestid As UInt32
        Public amount As Asset
    End Class
    Public Class recurrent_transfer
        Public Shared ReadOnly Property opid As Integer = 49
        Public [from] As String
        Public [to] As String
        Public amount As Asset
        Public memo As String
        Public recurrence As UInt16
        Public executions As UInt16
        Public extensions As Object() = {}
    End Class

End Class
