namespace Meraki.Api.Test.SerialNumberInfo;

public class Tests
{
	[Theory]
	[InlineData("Q2AT-1234-1234", "MC74", ProductType.Phone, false)]
	[InlineData("Q5AC-1234-1234", "CW9164I", ProductType.Wireless, false)]
	[InlineData("Q5AP-1234-1234", "CW9166I", ProductType.Wireless, false)]
	[InlineData("Q3PJ-1234-1234", "CW9166I", ProductType.Wireless, false)]
	[InlineData("Q3NS-1234-1234", "MV33M", ProductType.Camera, false)]
	public void GetFromSerialNumber(string serialNumber, string productName, ProductType productType, bool isVirtual)
	{
		var result = MerakiClient.GetInfoFromSerialNumber(serialNumber);
		_ = result.SerialNumber.Should().Be(serialNumber);
		_ = result.Model.Should().Be(productName);
		_ = result.ProductType.Should().Be(productType);
		_ = result.IsVirtual.Should().Be(isVirtual);

		if (result.EndOfSale is not null)
		{
			_ = result.EndOfSale.Value.Offset.Should().Be(TimeSpan.Zero);
			_ = result.EndOfSupport.Should().NotBeNull();
			_ = result.EndOfSaleNoticeUrl.Should().NotBeNull();
		}
	}
}