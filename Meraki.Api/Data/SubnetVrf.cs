namespace Meraki.Api.Data;

/// <summary>
/// The VRF of a site-to-site VPN subnet - Undocumented, observed in responses only
/// </summary>
[DataContract]
public class SubnetVrf
{
	/// <summary>
	/// The VRF name
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "name")]
	public string? Name { get; set; }
}
