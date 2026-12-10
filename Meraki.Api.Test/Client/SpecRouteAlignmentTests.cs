using System.Net;
using System.Text;

namespace Meraki.Api.Test.Client;

/// <summary>
/// Checks the verb, route, request body and response handling of methods aligned with Meraki's OpenAPI
/// spec (GA 1.77.0 and beta 1.77.0-beta.1), where the library's verb or route had drifted from the spec.
/// Each call goes through a real <see cref="MerakiClient"/> (so its section wiring and Refit settings are
/// exercised), whose transport is replaced by a handler that records the request and answers with the
/// status the spec documents. No credentials or network are needed.
/// </summary>
public class SpecRouteAlignmentTests
{
	private const string OrganizationId = "123456";
	private const string NetworkId = "N_1";
	private const string Serial = "Q2XX-XXXX-XXXX";
	private const string BaseUri = "https://api.meraki.com/api/v1";

	[Fact]
	public async Task DisconnectNetworkApplianceUmbrellaAccount_SendsPost_AndAccepts204()
	{
		var (client, handler) = CreateClient(HttpStatusCode.NoContent, null);
		using var clientScope = client;

		await client.Networks.Appliance.Umbrella.DisconnectNetworkApplianceUmbrellaAccountAsync(NetworkId, TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/account/disconnect");
	}

	[Fact]
	public async Task DisconnectNetworkApplianceUmbrellaAccount_ErrorStatus_ThrowsApiException()
	{
		var (client, _) = CreateClient(HttpStatusCode.BadRequest, """{"errors":["Umbrella is not connected"]}""");
		using var clientScope = client;

		var act = () => client.Networks.Appliance.Umbrella.DisconnectNetworkApplianceUmbrellaAccountAsync(NetworkId, TestContext.Current.CancellationToken);

		_ = await act.Should().ThrowAsync<ApiException>();
	}

	[Fact]
	public async Task ExclusionsNetworkApplianceUmbrellaDomains_SendsPutToDomainsExclusions()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"domains":["example.com"]}""");
		using var clientScope = client;

		var result = await client.Networks.Appliance.Umbrella.ExclusionsNetworkApplianceUmbrellaDomainsAsync(
			NetworkId,
			new NetworkUmbrellaAccountExcludeDomainsRequest { Domains = ["example.com"] },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/appliance/umbrella/domains/exclusions", """{"domains":["example.com"]}""");
		_ = result.Domains.Should().Equal("example.com");
	}

	[Fact]
	public async Task AddNetworkApplianceUmbrellaPolicies_SendsPostToPoliciesAdd()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"network":{"id":"N_1"},"policies":[{"id":"13408726"}]}""");
		using var clientScope = client;

		var result = await client.Networks.Appliance.Umbrella.AddNetworkApplianceUmbrellaPoliciesAsync(
			NetworkId,
			new NetworkApplianceUmbrellaPolicyRequest { Policy = new() { Id = "13408726" } },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/policies/add", """{"policy":{"id":"13408726"}}""");
		_ = result.Policies.Should().ContainSingle().Which.Id.Should().Be("13408726");
	}

	[Fact]
	public async Task RemoveNetworkApplianceUmbrellaPolicies_SendsPostToPoliciesRemove_AndAccepts204()
	{
		var (client, handler) = CreateClient(HttpStatusCode.NoContent, null);
		using var clientScope = client;

		await client.Networks.Appliance.Umbrella.RemoveNetworkApplianceUmbrellaPoliciesAsync(
			NetworkId,
			new NetworkApplianceUmbrellaPolicyRequest { Policy = new() { Id = "13408726" } },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/networks/N_1/appliance/umbrella/policies/remove", """{"policy":{"id":"13408726"}}""");
	}

	[Fact]
	public async Task ProtectionNetworkApplianceUmbrella_SendsPutToProtection()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"umbrella":{"organization":{"id":null},"origin":{"id":null}},"enabled":false}""");
		using var clientScope = client;

		var result = await client.Networks.Appliance.Umbrella.ProtectionNetworkApplianceUmbrellaAsync(
			NetworkId,
			new NetworkApplianceUmbrellaProtectionRequest { Enabled = false },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/appliance/umbrella/protection", """{"enabled":false}""");
		_ = result.Enabled.Should().BeFalse();
		_ = result.Umbrella.Origin.Id.Should().BeNull();
	}

	[Fact]
	public async Task GetOrganizationApplianceUmbrellaPoliciesByNetwork_SendsGetWithFiltersAndPaging()
	{
		var (client, handler) = CreateClient(
			HttpStatusCode.OK,
			"""{"items":[{"network":{"id":"N_1","name":"Branch"},"policies":[{"id":"1"}]}],"meta":{"counts":{"items":{"total":1,"remaining":0}}}}""");
		using var clientScope = client;

		var result = await client.Organizations.Appliance.Umbrella.GetOrganizationApplianceUmbrellaPoliciesByNetworkAsync(
			OrganizationId,
			perPage: 5,
			startingAfter: "a",
			networkIds: [NetworkId, "N_2"],
			cancellationToken: TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/organizations/123456/appliance/umbrella/policies/byNetwork?perPage=5&startingAfter=a&networkIds%5B%5D=N_1&networkIds%5B%5D=N_2");
		_ = result.Items.Should().ContainSingle().Which.Network.Name.Should().Be("Branch");
		_ = result.Meta.Counts!.Items!.Total.Should().Be(1);
	}

	[Fact]
	public async Task NetworkUmbrellaAccount_GetAndUpdate_UseNetworkUmbrellaAccountRoute()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"key":"k"}""");
		using var clientScope = client;

		var account = await client.Networks.Umbrella.GetNetworkUmbrellaAccountAsync(NetworkId, TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/networks/N_1/umbrella/account");
		_ = account.Key.Should().Be("k");

		_ = await client.Networks.Umbrella.UpdateNetworkUmbrellaAccountAsync(
			NetworkId,
			new NetworkUmbrellaAccountUpdateRequest { Key = "k", Secret = "s" },
			TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Put, $"{BaseUri}/networks/N_1/umbrella/account", """{"key":"k","secret":"s"}""");
	}

	[Fact]
	public async Task GetNetworkUmbrellaPolicies_SendsGet()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"policyId":"1","name":"Default","isDefault":true}""");
		using var clientScope = client;

		var result = await client.Networks.Umbrella.GetNetworkUmbrellaPoliciesAsync(NetworkId, TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/networks/N_1/umbrella/policies");
		_ = result.IsDefault.Should().BeTrue();
	}

	[Fact]
	public async Task GetOrganizationNacAuthorizationPolicies_SendsGetToPolicies()
	{
		var (client, handler) = CreateClient(
			HttpStatusCode.OK,
			"""[{"policyId":"p1","name":"Default","enabled":true,"rank":0,"version":"20","rules":[{"ruleId":"r1","name":"Default rule","rank":null,"enabled":true,"authorizationProfile":{"result":"PERMIT","vlan":{"value":"10","type":"CONSTANT"},"ipsk":{"value":"****","type":"CONSTANT","isMasked":true,"mode":"clientIpskOnly"}}}]}]""");
		using var clientScope = client;

		var result = await client.Organizations.Nac.Authorization.GetOrganizationNacAuthorizationPoliciesAsync(
			OrganizationId,
			["p1", "p2"],
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/organizations/123456/nac/authorization/policies?policyIds%5B%5D=p1&policyIds%5B%5D=p2");
		var rule = result.Should().ContainSingle().Which.Rules.Should().ContainSingle().Subject;
		_ = rule.Rank.Should().BeNull();
		_ = rule.AuthorizationProfile.Vlan!.Value.Should().Be("10");
		_ = rule.AuthorizationProfile.Ipsk!.Mode.Should().Be("clientIpskOnly");
	}

	[Fact]
	public async Task CreateOrganizationNacAuthorizationPolicyRule_SendsPost_WithRequiredFields_AndAccepts201()
	{
		var (client, handler) = CreateClient(HttpStatusCode.Created, """{"ruleId":"r1","policyset":{"policysetId":"p1"},"rank":10}""");
		using var clientScope = client;

		var created = await client.Organizations.Nac.Authorization.CreateOrganizationNacAuthorizationPolicyRuleAsync(
			OrganizationId,
			"p1",
			new OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest
			{
				Name = "rule",
				Rank = 10,
				AuthorizationProfile = new() { Result = "PERMIT", Ipsk = new() { IsMasked = true } }
			},
			TestContext.Current.CancellationToken);

		// A masked iPSK is preserved by sending isMasked alone: no blank value or type.
		handler.ShouldHaveSent(
			HttpMethod.Post,
			$"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules",
			"""{"name":"rule","rank":10,"authorizationProfile":{"result":"PERMIT","ipsk":{"isMasked":true}}}""");
		_ = created.Policyset!.PolicysetId.Should().Be("p1");
	}

	[Fact]
	public async Task UpdateOrganizationNacAuthorizationPolicyRule_SendsPutToRule()
	{
		var (client, handler) = CreateClient(HttpStatusCode.OK, """{"ruleId":"r1","enabled":true}""");
		using var clientScope = client;

		var updated = await client.Organizations.Nac.Authorization.UpdateOrganizationNacAuthorizationPolicyRuleAsync(
			OrganizationId,
			"p1",
			"r1",
			new OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest
			{
				Name = "rule",
				Rank = 1,
				Enabled = true,
				SourcePolicyVersion = "20",
				AuthorizationProfile = new() { Result = "DENY" }
			},
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(
			HttpMethod.Put,
			$"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules/r1",
			"""{"name":"rule","rank":1,"enabled":true,"sourcePolicyVersion":"20","authorizationProfile":{"result":"DENY"}}""");
		_ = updated.Enabled.Should().BeTrue();
	}

	[Theory]
	[InlineData("20", """{"sourcePolicyVersion":"20"}""")]
	[InlineData(null, "{}")]
	public async Task DeleteOrganizationNacAuthorizationPolicyRule_SendsDeleteWithBody_AndAccepts204(string? version, string expectedBody)
	{
		var (client, handler) = CreateClient(HttpStatusCode.NoContent, null);
		using var clientScope = client;

		await client.Organizations.Nac.Authorization.DeleteOrganizationNacAuthorizationPolicyRuleAsync(
			OrganizationId,
			"p1",
			"r1",
			new OrganizationNacAuthorizationPolicyRuleDeleteRequest { SourcePolicyVersion = version },
			TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Delete, $"{BaseUri}/organizations/123456/nac/authorization/policies/p1/rules/r1", expectedBody);
	}

	[Fact]
	public async Task LiveToolsPortsCycle_CreateAndGet_UsePortsCycleRoute()
	{
		var (client, handler) = CreateClient(HttpStatusCode.Created, """{"cyclePortId":"c1","status":"new"}""");
		using var clientScope = client;

		var created = await client.LiveTools.CyclePort.CreateDeviceLiveToolsPortsCycleAsync(
			Serial,
			new DeviceLiveToolsCyclePortCreateRequest { Ports = ["2", "8"] },
			TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Post, $"{BaseUri}/devices/Q2XX-XXXX-XXXX/liveTools/ports/cycle", """{"ports":["2","8"]}""");
		_ = created.CyclePortId.Should().Be("c1");

		_ = await client.LiveTools.CyclePort.GetDeviceLiveToolsPortsCycleAsync(Serial, "c1", TestContext.Current.CancellationToken);
		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/devices/Q2XX-XXXX-XXXX/liveTools/ports/cycle/c1");
	}

	[Fact]
	public async Task GetOrganizationDevicesPacketCaptureOpportunisticByNetwork_SendsGet()
	{
		var (client, handler) = CreateClient(
			HttpStatusCode.OK,
			"""[{"network":{"id":"N_1","name":"Branch"},"networkId":"N_1","name":"Branch","url":"https://example.com","productType":"wireless","enablement":{"networkWide":2,"serials":["Q2XX-XXXX-XXXX"],"tags":[]}}]""");
		using var clientScope = client;

		var result = await client.Organizations.Devices.PacketCapture.GetOrganizationDevicesPacketCaptureOpportunisticByNetworkAsync(
			OrganizationId,
			networkIds: [NetworkId],
			cancellationToken: TestContext.Current.CancellationToken);

		handler.ShouldHaveSent(HttpMethod.Get, $"{BaseUri}/organizations/123456/devices/packetCapture/opportunistic/byNetwork?networkIds%5B%5D=N_1");
		var entry = result.Should().ContainSingle().Subject;
		_ = entry.ProductType.Should().Be("wireless");
		_ = entry.Enablement.NetworkWide.Should().Be(2);
	}

	private static (MerakiClient Client, RecordingHandler Handler) CreateClient(HttpStatusCode statusCode, string? responseJson)
	{
		var handler = new RecordingHandler(statusCode, responseJson);
		var client = new MerakiClient(new MerakiClientOptions
		{
			ApiKey = "0000000000000000000000000000000000000000",
			UserAgent = "Meraki.Api.Test/1.0",
			MaxAttemptCount = 1,
			// Replace the transport: every request is answered here, never sent.
			WrapHttpMessageHandler = _ => handler
		});
		return (client, handler);
	}

	/// <summary>
	/// Records the last request and answers with the given status and JSON.
	/// </summary>
	private sealed class RecordingHandler(HttpStatusCode statusCode, string? responseJson) : HttpMessageHandler
	{
		public Uri? RequestUri { get; private set; }

		public HttpMethod? Method { get; private set; }

		public string Body { get; private set; } = string.Empty;

		public void ShouldHaveSent(HttpMethod method, string uri, string? body = null)
		{
			_ = Method.Should().Be(method);
			_ = RequestUri!.AbsoluteUri.Should().Be(uri);
			if (body is not null)
			{
				_ = Body.Should().Be(body);
			}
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
