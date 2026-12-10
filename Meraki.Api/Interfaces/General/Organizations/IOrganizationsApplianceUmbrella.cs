namespace Meraki.Api.Interfaces.General.Organizations;

/// <summary>
/// I Organizations Appliance Umbrella
/// </summary>
public interface IOrganizationsApplianceUmbrella
{
	/// <summary>
	/// List Umbrella policy IDs applied to MX networks in the organization. Each item includes network context.
	/// This endpoint is in beta.
	/// GET /organizations/{organizationId}/appliance/umbrella/policies/byNetwork
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId">Organization ID</param>
	/// <param name="perPage">The number of entries per page returned. Acceptable range is 3 - 1000. Default is 100.</param>
	/// <param name="startingAfter">A token used by the server to indicate the start of the page. This parameter should not be defined by client applications.</param>
	/// <param name="endingBefore">A token used by the server to indicate the end of the page. This parameter should not be defined by client applications.</param>
	/// <param name="networkIds">Filter results to only the given network IDs</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>A page of Umbrella policies applied, by network</returns>
	[ApiOperationId("getOrganizationApplianceUmbrellaPoliciesByNetwork")]
	[Get("/organizations/{organizationId}/appliance/umbrella/policies/byNetwork")]
	Task<OrganizationApplianceUmbrellaPoliciesByNetwork> GetOrganizationApplianceUmbrellaPoliciesByNetworkAsync(
		string organizationId,
		int? perPage = null,
		string? startingAfter = null,
		string? endingBefore = null,
		[AliasAs("networkIds[]")] List<string>? networkIds = null,
		CancellationToken cancellationToken = default
	);
}
