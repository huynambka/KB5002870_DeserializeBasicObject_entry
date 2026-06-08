using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class LastIdFilter : UserInputFilter
{
	private TypeDescriptorCollection entityIdFieldTypeDescriptors;

	public LastIdFilter(FilterDescriptor fd, MethodInstance mi)
		: base(fd, mi)
	{
		DataClass dataClass = fd.GetMethod().GetDataClass();
		if (dataClass is Entity)
		{
			IdentifierCollection identifiers = ((Entity)dataClass).GetIdentifiers();
			entityIdFieldTypeDescriptors = new TypeDescriptorCollection();
			TypeDescriptorCollection typeDescriptors = fd.GetTypeDescriptors();
			foreach (Identifier item in identifiers)
			{
				foreach (TypeDescriptor item2 in typeDescriptors)
				{
					if (item2.ContainsIdentifier)
					{
						if (item2.GetIdentifier().Id == item.Id)
						{
							entityIdFieldTypeDescriptors.Add(item2);
							base[item2.Id] = GetMinValue(item2);
							if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
							{
								PortalLog.LogStringTag(925987700u, ULSCat.msoulscat_SPS_BusinessData, "Associating Identifier with Id '" + item.Id + "' with TypeDescriptor with Id '" + item2.Id + "' for LastIdFilter");
							}
						}
						continue;
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8879), new object[1] { item2 }), item2, "Identifier");
				}
			}
			if (entityIdFieldTypeDescriptors.Count != identifiers.Count)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8880), new object[3] { base.FilterValueCount, identifiers.Count, identifiers.Count }), fd, "TypeDescriptors");
			}
			return;
		}
		throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8881), fd, "TypeName");
	}

	public void SetValue(IList<object> orderedSubIdentifierList)
	{
		if (orderedSubIdentifierList.Count != entityIdFieldTypeDescriptors.Count)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8882), new object[2] { orderedSubIdentifierList.Count, entityIdFieldTypeDescriptors.Count }));
		}
		int num = 0;
		foreach (TypeDescriptor entityIdFieldTypeDescriptor in entityIdFieldTypeDescriptors)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987701u, ULSCat.msoulscat_SPS_BusinessData, "Setting LastIdFilter subidentifier " + num + " to '" + orderedSubIdentifierList[num].ToString() + "'");
			}
			base[entityIdFieldTypeDescriptor.Id] = orderedSubIdentifierList[checked(num++)];
		}
	}

	protected virtual object GetMinValue(TypeDescriptor td)
	{
		object result = null;
		Type dotNetType = td.GetParameter().TypeReflector.GetDotNetType(td);
		if (dotNetType.Equals(typeof(short)))
		{
			result = short.MinValue;
		}
		else if (dotNetType.Equals(typeof(int)))
		{
			result = int.MinValue;
		}
		else if (dotNetType.Equals(typeof(long)))
		{
			result = long.MinValue;
		}
		else if (dotNetType.Equals(typeof(byte)))
		{
			result = (byte)0;
		}
		else if (dotNetType.Equals(typeof(ushort)))
		{
			result = (ushort)0;
		}
		else if (dotNetType.Equals(typeof(uint)))
		{
			result = 0u;
		}
		else if (dotNetType.Equals(typeof(ulong)))
		{
			result = 0uL;
		}
		else if (dotNetType.Equals(typeof(double)))
		{
			result = double.MinValue;
		}
		else if (dotNetType.Equals(typeof(float)))
		{
			result = float.MinValue;
		}
		else if (dotNetType.Equals(typeof(decimal)))
		{
			result = decimal.MinValue;
		}
		else if (dotNetType.Equals(typeof(string)))
		{
			result = "";
		}
		else if (dotNetType.Equals(typeof(DateTime)))
		{
			result = DateTime.MinValue;
		}
		else if (dotNetType.Equals(typeof(bool)))
		{
			result = false;
		}
		return result;
	}
}
