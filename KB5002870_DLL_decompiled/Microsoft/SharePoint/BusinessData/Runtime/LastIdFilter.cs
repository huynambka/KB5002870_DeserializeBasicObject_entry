using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class LastIdFilter : UserInputFilter
{
	private TypeDescriptorCollection entityIdFieldTypeDescriptors;

	private IList<object> filterIdValues;

	public override int ValueCount => 1;

	public override object this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return filterIdValues;
		}
		set
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (value is IList<object> value2)
			{
				SetValue(value2);
				filterIdValues = value2;
				return;
			}
			throw new ArgumentException("value");
		}
	}

	public LastIdFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		IDataClass dataClass = fd.GetMethod().GetDataClass();
		IEntity val = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
		if (val != null)
		{
			IIdentifierCollection identifiers = val.GetIdentifiers();
			entityIdFieldTypeDescriptors = new TypeDescriptorCollection();
			ITypeDescriptorCollection typeDescriptors = fd.GetTypeDescriptors();
			foreach (IIdentifier item in (IEnumerable<IIdentifier>)identifiers)
			{
				foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptors)
				{
					if (item2.ContainsIdentifier)
					{
						if (((IMetadataStruct)item2.GetIdentifier()).Id == ((IMetadataStruct)item).Id)
						{
							entityIdFieldTypeDescriptors.Add(item2);
							base[item2] = GetMinValue(item2);
							if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
							{
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Associating Identifier with Id '" + ((IMetadataStruct)item).Id + "' with TypeDescriptor with Id '" + ((IMetadataStruct)item2).Id + "' for LastIdFilter");
							}
						}
						continue;
					}
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs0"), new object[1] { item2 }), (IMetadataObject)(object)item2, "Identifier", ExceptionHelper.Instance);
				}
			}
			if (entityIdFieldTypeDescriptors.Count != ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs1"), new object[3]
				{
					base.FilterValuesTDCount,
					((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count,
					((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count
				}), (IMetadataObject)(object)fd, "TypeDescriptors", ExceptionHelper.Instance);
			}
			return;
		}
		throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs2"), (IMetadataObject)(object)fd, "TypeName", ExceptionHelper.Instance);
	}

	public override Type GetValueType()
	{
		return typeof(IList<object>);
	}

	public void SetValue(IList<object> orderedSubIdentifierList)
	{
		if (orderedSubIdentifierList.Count != entityIdFieldTypeDescriptors.Count)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs3"), new object[2] { orderedSubIdentifierList.Count, entityIdFieldTypeDescriptors.Count }));
		}
		int num = 0;
		foreach (ITypeDescriptor entityIdFieldTypeDescriptor in entityIdFieldTypeDescriptors)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Setting LastIdFilter subidentifier " + num + " to '" + orderedSubIdentifierList[num].ToString() + "'");
			}
			base[entityIdFieldTypeDescriptor] = orderedSubIdentifierList[num++];
		}
	}

	private object GetMinValue(ITypeDescriptor td)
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
