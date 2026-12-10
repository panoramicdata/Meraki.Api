namespace Meraki.Api.Data;

/// <summary>
/// Request to update network-wide Umbrella account settings
/// </summary>
[DataContract]
public class NetworkUmbrellaAccountUpdateRequest
{
	/// <summary>
	/// API key generated from Umbrella dashboard
	/// </summary>
	[DataMember(Name = "key")]
	public string Key { get; set; } = string.Empty;

	/// <summary>
	/// API secret generated from Umbrella dashboard
	/// </summary>
	[DataMember(Name = "secret")]
	public string Secret { get; set; } = string.Empty;
}
