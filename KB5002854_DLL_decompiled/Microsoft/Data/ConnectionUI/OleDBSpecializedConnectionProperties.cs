using System;
using System.ComponentModel;

namespace Microsoft.Data.ConnectionUI;

public class OleDBSpecializedConnectionProperties : OleDBConnectionProperties
{
	private string _provider;

	public OleDBSpecializedConnectionProperties(string provider)
	{
		_provider = provider;
		LocalReset();
	}

	public override void Reset()
	{
		base.Reset();
		LocalReset();
	}

	protected override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		bool disableProviderSelection = base.DisableProviderSelection;
		try
		{
			base.DisableProviderSelection = true;
			return base.GetProperties(attributes);
		}
		finally
		{
			base.DisableProviderSelection = disableProviderSelection;
		}
	}

	private void LocalReset()
	{
		this["Provider"] = _provider;
	}
}
