namespace Meraki.Api.Data;

/// <summary>
/// Network-wide Umbrella account settings
/// </summary>
[DataContract]
public class NetworkUmbrellaAccount
{
	/// <summary>
	/// API key generated from Umbrella dashboard
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "key")]
	public string Key { get; set; } = string.Empty;
}
