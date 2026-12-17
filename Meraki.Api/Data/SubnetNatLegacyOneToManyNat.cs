namespace Meraki.Api.Data;

/// <summary>
/// Legacy one-to-many NAT settings of a site-to-site VPN subnet - Undocumented, observed in responses only
/// </summary>
[DataContract]
public class SubnetNatLegacyOneToManyNat
{
	/// <summary>
	/// Whether legacy one-to-many NAT is enabled
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "enabled")]
	public bool? Enabled { get; set; }
}
