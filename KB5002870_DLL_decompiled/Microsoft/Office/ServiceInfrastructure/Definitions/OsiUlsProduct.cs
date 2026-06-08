using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiUlsProduct
{
	public string Symbol { get; private set; }

	public string FriendlyName { get; private set; }

	public Guid ProductGuid { get; private set; }

	public OsiUlsProduct(string symbol, string friendlyName)
		: this(symbol, friendlyName, Guid.Empty)
	{
	}

	public OsiUlsProduct(string symbol, string friendlyName, Guid legacyProductId)
	{
		if (symbol == null)
		{
			throw new ArgumentNullException("symbol");
		}
		if (friendlyName == null)
		{
			throw new ArgumentNullException("friendlyName");
		}
		Symbol = symbol;
		FriendlyName = friendlyName;
		ProductGuid = ((Guid.Empty == legacyProductId) ? GenerateGuidFromString(symbol) : legacyProductId);
	}

	private static Guid GenerateGuidFromString(string str)
	{
		byte[] bytes = BitConverter.GetBytes(Crc.CalcCrc32(str));
		byte[] array = new byte[16];
		Array.Copy(bytes, 2, array, 2, 2);
		return new Guid(array);
	}

	public override int GetHashCode()
	{
		return Symbol.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (!(other is OsiUlsProduct osiUlsProduct))
		{
			return false;
		}
		return Symbol.Equals(osiUlsProduct.Symbol);
	}
}
