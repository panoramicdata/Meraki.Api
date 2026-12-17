namespace Meraki.Api.Data;

/// <summary>
/// An address of a site-to-site VPN subnet - Undocumented, observed in responses only
/// </summary>
[DataContract]
public class SubnetAddress
{
	/// <summary>
	/// The IP version. The only observed value is 'ipv4'.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "ipVersion")]
	public string? IpVersion { get; set; }

	/// <summary>
	/// The subnet in CIDR notation
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "subnet")]
	public string? Subnet { get; set; }

	/// <summary>
	/// The origin of the address. Observed as null or 'any'.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "origin")]
	public string? Origin { get; set; }

	/// <summary>
	/// The address pool. Only null has been observed.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "pool")]
	public string? Pool { get; set; }

	/// <summary>
	/// The subnet mask. Only null has been observed.
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "mask")]
	public string? Mask { get; set; }
}
