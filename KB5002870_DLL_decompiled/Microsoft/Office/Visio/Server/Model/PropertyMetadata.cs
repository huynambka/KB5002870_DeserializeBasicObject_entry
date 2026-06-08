using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PropertyMetadata
{
	private ILValueToken defaultToken;

	private bool themeable;

	public PropertyMetadata(ILValueToken defaultToken, bool themeable = false)
	{
		if (defaultToken == null)
		{
			throw new ArgumentNullException("defaultToken");
		}
		this.defaultToken = defaultToken;
		this.themeable = themeable;
	}

	internal static void Apply(PropertyMetadata metadata, MetaProperty property)
	{
		if (metadata != null)
		{
			if (metadata.themeable && property.IsComposite)
			{
				throw new ArgumentException(null, "metadata");
			}
			property.Themeable = metadata.themeable;
			property.DefaultToken = metadata.defaultToken;
		}
		else
		{
			property.Themeable = false;
			property.DefaultToken = TokenFactory.CreateDefaultToken(property);
		}
	}
}
