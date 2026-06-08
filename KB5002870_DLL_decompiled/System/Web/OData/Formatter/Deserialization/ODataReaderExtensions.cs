using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public static class ODataReaderExtensions
{
	public static ODataItemBase ReadResourceOrResourceSet(this ODataReader reader)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		if (reader == null)
		{
			throw Error.ArgumentNull("reader");
		}
		ODataItemBase result = null;
		Stack<ODataItemBase> stack = new Stack<ODataItemBase>();
		while (reader.Read())
		{
			ODataReaderState state = reader.State;
			switch (state - 1)
			{
			case 2:
			{
				ODataResource val = (ODataResource)reader.Item;
				ODataResourceWrapper oDataResourceWrapper = null;
				if (val != null)
				{
					oDataResourceWrapper = new ODataResourceWrapper(val);
				}
				if (stack.Count == 0)
				{
					result = oDataResourceWrapper;
				}
				else
				{
					ODataItemBase oDataItemBase = stack.Peek();
					if (oDataItemBase is ODataResourceSetWrapper oDataResourceSetWrapper2)
					{
						oDataResourceSetWrapper2.Resources.Add(oDataResourceWrapper);
					}
					else
					{
						ODataNestedResourceInfoWrapper oDataNestedResourceInfoWrapper3 = (ODataNestedResourceInfoWrapper)oDataItemBase;
						oDataNestedResourceInfoWrapper3.NestedItems.Add(oDataResourceWrapper);
					}
				}
				stack.Push(oDataResourceWrapper);
				break;
			}
			case 3:
				stack.Pop();
				break;
			case 4:
			{
				ODataNestedResourceInfo item4 = (ODataNestedResourceInfo)reader.Item;
				ODataNestedResourceInfoWrapper item5 = new ODataNestedResourceInfoWrapper(item4);
				ODataResourceWrapper oDataResourceWrapper2 = (ODataResourceWrapper)stack.Peek();
				oDataResourceWrapper2.NestedResourceInfos.Add(item5);
				stack.Push(item5);
				break;
			}
			case 5:
				stack.Pop();
				break;
			case 0:
			{
				ODataResourceSet item3 = (ODataResourceSet)reader.Item;
				ODataResourceSetWrapper oDataResourceSetWrapper = new ODataResourceSetWrapper(item3);
				if (stack.Count > 0)
				{
					ODataNestedResourceInfoWrapper oDataNestedResourceInfoWrapper2 = (ODataNestedResourceInfoWrapper)stack.Peek();
					oDataNestedResourceInfoWrapper2.NestedItems.Add(oDataResourceSetWrapper);
				}
				else
				{
					result = oDataResourceSetWrapper;
				}
				stack.Push(oDataResourceSetWrapper);
				break;
			}
			case 1:
				stack.Pop();
				break;
			case 6:
			{
				ODataEntityReferenceLink item = (ODataEntityReferenceLink)reader.Item;
				ODataEntityReferenceLinkBase item2 = new ODataEntityReferenceLinkBase(item);
				ODataNestedResourceInfoWrapper oDataNestedResourceInfoWrapper = (ODataNestedResourceInfoWrapper)stack.Peek();
				oDataNestedResourceInfoWrapper.NestedItems.Add(item2);
				break;
			}
			}
		}
		return result;
	}
}
