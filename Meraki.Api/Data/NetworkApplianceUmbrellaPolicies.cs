namespace Meraki.Api.Data;

/// <summary>
/// Umbrella policies applied to an MX network
/// </summary>
[DataContract]
public class NetworkApplianceUmbrellaPolicies
{
	/// <summary>
	/// The MX network to which these Umbrella policies are applied
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "network")]
	public NetworkApplianceUmbrellaPoliciesNetwork Network { get; set; } = new();

	/// <summary>
	/// Umbrella policies applied to the network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "policies")]
	public List<NetworkApplianceUmbrellaPolicyReference> Policies { get; set; } = [];
}
