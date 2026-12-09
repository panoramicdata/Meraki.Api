using Meraki.Api.Interfaces.General.LiveTools;
using Meraki.Api.Interfaces.General.Networks;
using Meraki.Api.Interfaces.General.Organizations;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;

namespace Meraki.Api.Test.Client;

/// <summary>
/// Checks the verb and route of methods aligned with Meraki's OpenAPI spec (GA 1.77.0 and beta
/// 1.77.0-beta.1), where the library's verb or route had drifted from the spec. The Refit client is
/// built with the same settings as <see cref="MerakiClient"/>, over a handler that records the request,
/// so no credentials or network are needed.
/// </summary>
public class SpecRouteAlignmentTests
{
	private const string OrganizationId = "123456";
	private const string NetworkId = "N_1";
	private const string Serial = "Q2XX-XXXX-XXXX";
	private const string BaseUri = "https://api.meraki.com/api/v1";

	[Fact]
	public async Task DisconnectNetworkApplianceUmbrellaAccount_SendsPost()
	{
		var (client, handler) = CreateClient<INetworksApplianceUmbrella>(HttpStatusCode.NoContent, null);

		await client.DisconnectNetworkApplianceUmbrellaAccountAsync(NetworkId, TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/account/disconnect");
	}

	[Fact]
	public async Task ExclusionsNetworkApplianceUmbrellaDomains_SendsPutToDomainsExclusions()
	{
		var (client, handler) = CreateClient<INetworksApplianceUmbrella>(HttpStatusCode.OK, """{"domains":["example.com"]}""");

		var result = await client.ExclusionsNetworkApplianceUmbrellaDomainsAsync(
			NetworkId,
			new NetworkUmbrellaAccountExcludeDomainsRequest { Domains = ["example.com"] },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/appliance/umbrella/domains/exclusions");
		_ = handler.Body.Should().Contain("\"domains\":[\"example.com\"]");
		_ = result.Domains.Should().Equal("example.com");
	}

	[Fact]
	public async Task AddNetworkApplianceUmbrellaPolicies_SendsPostToPoliciesAdd()
	{
		var (client, handler) = CreateClient<INetworksApplianceUmbrella>(
			HttpStatusCode.OK,
			"""{"network":{"id":"N_1"},"policies":[{"id":"13408726"}]}""");

		var result = await client.AddNetworkApplianceUmbrellaPoliciesAsync(
			NetworkId,
			new NetworkApplianceUmbrellaPolicyRequest { Policy = new() { Id = "13408726" } },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/policies/add");
		_ = handler.Body.Should().Contain("\"policy\":{\"id\":\"13408726\"}");
		_ = result.Policies.Should().ContainSingle().Which.Id.Should().Be("13408726");
	}

	[Fact]
	public async Task RemoveNetworkApplianceUmbrellaPolicies_SendsPostToPoliciesRemove()
	{
		var (client, handler) = CreateClient<INetworksApplianceUmbrella>(HttpStatusCode.NoContent, null);

		await client.RemoveNetworkApplianceUmbrellaPoliciesAsync(
			NetworkId,
			new NetworkApplianceUmbrellaPolicyRequest { Policy = new() { Id = "13408726" } },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/policies/remove");
	}

	[Fact]
	public async Task ProtectionNetworkApplianceUmbrella_SendsPutToProtection()
	{
		var (client, handler) = CreateClient<INetworksApplianceUmbrella>(
			HttpStatusCode.OK,
			"""{"umbrella":{"organization":{"id":null},"origin":{"id":null}},"enabled":false}""");

		var result = await client.ProtectionNetworkApplianceUmbrellaAsync(
			NetworkId,
			new NetworkApplianceUmbrellaProtectionRequest { Enabled = false },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/appliance/umbrella/protection");
		_ = result.Enabled.Should().BeFalse();
		_ = result.Umbrella.Origin.Id.Should().BeNull();
	}

	[Fact]
	public async Task GetOrganizationApplianceUmbrellaPoliciesByNetwork_SendsGetWithNetworkIds()
	{
		var (client, handler) = CreateClient<IOrganizationsApplianceUmbrella>(
			HttpStatusCode.OK,
			"""{"items":[{"network":{"id":"N_1","name":"Branch"},"policies":[{"id":"1"}]}],"meta":{"counts":{"items":{"total":1,"remaining":0}}}}""");

		var result = await client.GetOrganizationApplianceUmbrellaPoliciesByNetworkAsync(
			OrganizationId,
			networkIds: [NetworkId],
			cancellationToken: TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/organizations/123456/appliance/umbrella/policies/byNetwork?networkIds%5B%5D=N_1");
		_ = result.Items.Should().ContainSingle().Which.Network.Name.Should().Be("Branch");
	}

	[Fact]
	public async Task NetworkUmbrellaAccount_GetAndUpdate_UseNetworkUmbrellaAccountRoute()
	{
		var (client, handler) = CreateClient<INetworksUmbrella>(HttpStatusCode.OK, """{"key":"k"}""");

		_ = await client.GetNetworkUmbrellaAccountAsync(NetworkId, TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/networks/N_1/umbrella/account");

		_ = await client.UpdateNetworkUmbrellaAccountAsync(
			NetworkId,
			new NetworkUmbrellaAccountUpdateRequest { Key = "k", Secret = "s" },
			TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/umbrella/account");
	}

	[Fact]
	public async Task GetNetworkUmbrellaPolicies_SendsGet()
	{
		var (client, handler) = CreateClient<INetworksUmbrella>(HttpStatusCode.OK, """{"policyId":"1","name":"Default","isDefault":true}""");

		var result = await client.GetNetworkUmbrellaPoliciesAsync(NetworkId, TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/networks/N_1/umbrella/policies");
		_ = result.IsDefault.Should().BeTrue();
	}

	[Fact]
	public async Task GetOrganizationNacAuthorizationPolicies_SendsGetToPolicies()
	{
		var (client, handler) = CreateClient<IOrganizationsNacAuthorization>(
			HttpStatusCode.OK,
			"""[{"policyId":"p1","name":"Default","enabled":true,"rank":0,"version":"20","rules":[{"ruleId":"r1","name":"Default rule","rank":null,"enabled":true,"authorizationProfile":{"result":"PERMIT","vlan":{"value":"10","type":"CONSTANT"}}}]}]""");

		var result = await client.GetOrganizationNacAuthorizationPoliciesAsync(
			OrganizationId,
			["p1"],
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/organizations/123456/nac/authorization/policies?policyIds%5B%5D=p1");
		var rule = result.Should().ContainSingle().Which.Rules.Should().ContainSingle().Subject;
		_ = rule.Rank.Should().BeNull();
		_ = rule.AuthorizationProfile.Vlan!.Value.Should().Be("10");
	}

	[Fact]
	public async Task NacAuthorizationPolicyRule_CreateUpdateDelete_UsePolicyRulesRoute()
	{
		var (client, handler) = CreateClient<IOrganizationsNacAuthorization>(HttpStatusCode.OK, """{"ruleId":"r1","policyset":{"policysetId":"p1"}}""");
		var request = new OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest
		{
			Name = "rule",
			SourcePolicyVersion = "20",
			AuthorizationProfile = new() { Result = "PERMIT" }
		};

		var created = await client.CreateOrganizationNacAuthorizationPolicyRuleAsync(OrganizationId, "p1", request, TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules");
		_ = created.PolicySet!.PolicySetId.Should().Be("p1");

		_ = await client.UpdateOrganizationNacAuthorizationPolicyRuleAsync(OrganizationId, "p1", "r1", request, TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules/r1");

		await client.DeleteOrganizationNacAuthorizationPolicyRuleAsync(
			OrganizationId,
			"p1",
			"r1",
			new OrganizationNacAuthorizationPolicyRuleDeleteRequest { SourcePolicyVersion = "20" },
			TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Delete, $"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules/r1");
		_ = handler.Body.Should().Contain("\"sourcePolicyVersion\":\"20\"");
	}

	[Fact]
	public async Task LiveToolsPortsCycle_CreateAndGet_UsePortsCycleRoute()
	{
		var (client, handler) = CreateClient<ILiveToolsCyclePort>(HttpStatusCode.OK, """{"cyclePortId":"c1","status":"new"}""");

		_ = await client.CreateDeviceLiveToolsPortsCycleAsync(
			Serial,
			new DeviceLiveToolsCyclePortCreateRequest { Ports = ["2"] },
			TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/devices/Q2XX-XXXX-XXXX/liveTools/ports/cycle");

		_ = await client.GetDeviceLiveToolsPortsCycleAsync(Serial, "c1", TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/devices/Q2XX-XXXX-XXXX/liveTools/ports/cycle/c1");
	}

	private static (T Client, RecordingHandler Handler) CreateClient<T>(HttpStatusCode statusCode, string? responseJson)
	{
		var options = new MerakiClientOptions
		{
			ApiKey = "0000000000000000000000000000000000000000",
			UserAgent = "Meraki.Api.Test/1.0"
		};

		var handler = new RecordingHandler(statusCode, responseJson);
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(BaseUri) };

		// Must match the RefitSettings in the MerakiClient constructor.
		var settings = new RefitSettings
		{
			ContentSerializer = new CustomNewtonsoftJsonContentSerializer(options, NullLogger.Instance),
			CollectionFormat = CollectionFormat.Multi
		};

		return (RestService.For<T>(httpClient, settings), handler);
	}

	/// <summary>
	/// Records the last request and answers with the given status and JSON.
	/// </summary>
	private sealed class RecordingHandler(HttpStatusCode statusCode, string? responseJson) : HttpMessageHandler
	{
		public Uri? RequestUri { get; private set; }

		public HttpMethod? Method { get; private set; }

		public string Body { get; private set; } = string.Empty;

		public void ShouldHaveSent(HttpMethod method, string uri)
		{
			_ = Method.Should().Be(method);
			_ = RequestUri!.AbsoluteUri.Should().Be(uri);
		}

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			RequestUri = request.RequestUri;
			Method = request.Method;
			Body = request.Content is null
				? string.Empty
				: await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
			var response = new HttpResponseMessage(statusCode) { RequestMessage = request };
			if (responseJson is not null)
			{
				response.Content = new StringContent(responseJson, Encoding.UTF8, "application/json");
			}

			return response;
		}
	}
}
