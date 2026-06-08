using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Feeding;

[Serializable]
internal class VariantProperties
{
	public VarEnum m_type;

	public List<object> m_values = new List<object>();
}
