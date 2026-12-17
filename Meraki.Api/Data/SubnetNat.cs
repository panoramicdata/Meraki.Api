namespace Meraki.Api.Data;

/// <summary>
/// SubnetNat - Undocumented
/// </summary>
[DataContract]
public class SubnetNat
{
	/// <summary>
	/// Undocumented
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "enabled")]
	public bool? Enabled { get; set; }

	/// <summary>
	/// The translated subnet (in CIDR notation) that will be used in the VPN tunnel
	/// </summary>
	[ApiAccess(ApiAccess.ReadUpdate)]
	[DataMember(Name = "remoteSubnet")]
	public string? RemoteSubnet { get; set; }

	/// <summary>
	/// Legacy VPN NAT settings. Marked as deprecated in the Meraki OpenAPI spec, which does not describe its contents.
	/// Modelled as read-only.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "legacy")]
	public SubnetNatLegacy? Legacy { get; set; }
}
