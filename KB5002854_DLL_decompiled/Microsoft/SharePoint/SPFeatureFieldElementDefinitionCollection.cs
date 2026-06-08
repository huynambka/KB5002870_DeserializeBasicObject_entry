using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint;

internal class SPFeatureFieldElementDefinitionCollection
{
	public SPFeaturePropertyCollection props;

	public List<SPFieldElement> elements;

	public Hashtable dictId;

	public Hashtable htName;

	public SPFeatureFieldElementDefinitionCollection(SPFeaturePropertyCollection props)
	{
		this.props = props;
		elements = new List<SPFieldElement>();
		dictId = new Hashtable();
		htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
	}
}
