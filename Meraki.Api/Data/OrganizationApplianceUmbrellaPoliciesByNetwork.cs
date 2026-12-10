namespace Meraki.Api.Data;

/// <summary>
/// Umbrella policy IDs applied to MX networks in an organization, by network
/// </summary>
[DataContract]
public class OrganizationApplianceUmbrellaPoliciesByNetwork
	: ItemsResponseWithMeta<NetworkApplianceUmbrellaPolicies>
{
	/// <summary>
	/// Umbrella policies applied to an MX network, organized by network
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "items")]
	public override List<NetworkApplianceUmbrellaPolicies> Items { get; set; } = [];
}
