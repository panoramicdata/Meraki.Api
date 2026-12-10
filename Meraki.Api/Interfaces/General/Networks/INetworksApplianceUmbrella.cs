namespace Meraki.Api.Interfaces.General.Networks;
/// <summary>
/// I Networks Appliance Umbrella
/// </summary>
public interface INetworksApplianceUmbrella
{
	/// <summary>
	/// Connect to Cisco Umbrella account to this network
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="request"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("connectNetworkApplianceUmbrellaAccount")]
	[Post("/networks/{networkId}/appliance/umbrella/account/connect")]
	Task<NetworkUmbrellaAccountConnectResponse> ConnectNetworkApplianceUmbrellaAccountAsync(
		string networkId,
		[Body] NetworkUmbrellaAccountConnectRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Disconnect Umbrella account from this network
	/// POST /networks/{networkId}/appliance/umbrella/account/disconnect
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="cancellationToken"></param>
	[ApiOperationId("disconnectNetworkApplianceUmbrellaAccount")]
	[Post("/networks/{networkId}/appliance/umbrella/account/disconnect")]
	Task DisconnectNetworkApplianceUmbrellaAccountAsync(
		string networkId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Disable umbrella protection for an MX network
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("disableNetworkApplianceUmbrellaProtection")]
	[Delete("/networks/{networkId}/appliance/umbrella/disableProtection")]
	Task<NetworkUmbrellaAccountActionResponse> DisableNetworkApplianceUmbrellaProtectionAsync(
		string networkId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Enable umbrella protection for an MX network
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("enableNetworkApplianceUmbrellaProtection")]
	[Post("/networks/{networkId}/appliance/umbrella/enableProtection")]
	Task<NetworkUmbrellaAccountActionResponse> EnableNetworkApplianceUmbrellaProtectionAsync(
		string networkId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Specify one or more domain names to be excluded from being routed to Cisco Umbrella.
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="request"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("excludeNetworkApplianceUmbrellaDomains")]
	[Put("/networks/{networkId}/appliance/umbrella/excludeDomains")]
	[Obsolete("This route is not in Meraki's OpenAPI spec (GA 1.77.0, beta 1.77.0-beta.1). Use ExclusionsNetworkApplianceUmbrellaDomainsAsync (PUT /networks/{networkId}/appliance/umbrella/domains/exclusions).")]
	Task<NetworkUmbrellaAccountActionResponse> ExcludeNetworkApplianceUmbrellaDomainsAsync(
		string networkId,
		[Body] NetworkUmbrellaAccountExcludeDomainsRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Update umbrella policies applied to MX network.
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId"></param>
	/// <param name="request"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("policiesNetworkApplianceUmbrella")]
	[Put("/networks/{networkId}/appliance/umbrella/policies")]
	Task<NetworkUmbrellaAccountActionResponse> PoliciesNetworkApplianceUmbrellaAsync(
		string networkId,
		[Body] NetworkUmbrellaAccountPoliciesRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Specify one or more domain names to be excluded from being routed to Cisco Umbrella.
	/// Each call replaces the full exclusion list.
	/// PUT /networks/{networkId}/appliance/umbrella/domains/exclusions
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="request">The domain names to exclude</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The domain names now excluded</returns>
	[ApiOperationId("exclusionsNetworkApplianceUmbrellaDomains")]
	[Put("/networks/{networkId}/appliance/umbrella/domains/exclusions")]
	Task<NetworkApplianceUmbrellaDomainsExclusions> ExclusionsNetworkApplianceUmbrellaDomainsAsync(
		string networkId,
		[Body] NetworkUmbrellaAccountExcludeDomainsRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Add one Cisco Umbrella DNS security policy to an MX network by policy ID.
	/// Idempotent: if the policy is already applied, the request succeeds and returns the current policy set unchanged.
	/// POST /networks/{networkId}/appliance/umbrella/policies/add
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="request">The Umbrella policy to add</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The network and the Umbrella policies now applied to it</returns>
	[ApiOperationId("addNetworkApplianceUmbrellaPolicies")]
	[Post("/networks/{networkId}/appliance/umbrella/policies/add")]
	Task<NetworkApplianceUmbrellaPolicies> AddNetworkApplianceUmbrellaPoliciesAsync(
		string networkId,
		[Body] NetworkApplianceUmbrellaPolicyRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Remove one Cisco Umbrella DNS security policy from an MX network by policy ID.
	/// POST /networks/{networkId}/appliance/umbrella/policies/remove
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="request">The Umbrella policy to remove</param>
	/// <param name="cancellationToken">The cancellation token</param>
	[ApiOperationId("removeNetworkApplianceUmbrellaPolicies")]
	[Post("/networks/{networkId}/appliance/umbrella/policies/remove")]
	Task RemoveNetworkApplianceUmbrellaPoliciesAsync(
		string networkId,
		[Body] NetworkApplianceUmbrellaPolicyRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Enable or disable umbrella protection for an appliance network.
	/// When enabled is false, the Umbrella organization and origin IDs are null in the response.
	/// PUT /networks/{networkId}/appliance/umbrella/protection
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="request">Whether protection is enabled</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The Umbrella protection state of the network</returns>
	[ApiOperationId("protectionNetworkApplianceUmbrella")]
	[Put("/networks/{networkId}/appliance/umbrella/protection")]
	Task<NetworkApplianceUmbrellaProtection> ProtectionNetworkApplianceUmbrellaAsync(
		string networkId,
		[Body] NetworkApplianceUmbrellaProtectionRequest request,
		CancellationToken cancellationToken = default
	);
}
