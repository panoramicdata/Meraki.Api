namespace Meraki.Api.Data;

/// <summary>
/// Legacy VPN NAT settings of a site-to-site VPN subnet. Deprecated by Meraki.
/// The contents are undocumented and taken from live API responses.
/// </summary>
[DataContract]
public class SubnetNatLegacy
{
	/// <summary>
	/// The legacy one-to-many NAT settings
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "oneToManyNat")]
	public SubnetNatLegacyOneToManyNat? OneToManyNat { get; set; }
}
