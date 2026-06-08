using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint;

internal class SPFeatureContentTypeElementDefinitionCollection
{
	public SPFeaturePropertyCollection props;

	public List<SPContentTypeElement> elements;

	public Hashtable dictId;

	public Hashtable htName;

	public SPFeatureContentTypeElementDefinitionCollection(SPFeaturePropertyCollection props)
	{
		this.props = props;
		elements = new List<SPContentTypeElement>();
		dictId = new Hashtable();
		htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
	}
}
