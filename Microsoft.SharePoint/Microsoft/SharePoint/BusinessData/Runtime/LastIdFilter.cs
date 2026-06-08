using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200370D RID: 14093
	internal class LastIdFilter : UserInputFilter
	{
		// Token: 0x060209B0 RID: 133552 RVA: 0x00B52AF8 File Offset: 0x00B50CF8
		public LastIdFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			IEntity entity = fd.GetMethod().GetDataClass() as IEntity;
			if (entity == null)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs2"), fd, "TypeName", ExceptionHelper.Instance);
			}
			IIdentifierCollection identifiers = entity.GetIdentifiers();
			this.entityIdFieldTypeDescriptors = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
			ITypeDescriptorCollection typeDescriptors = fd.GetTypeDescriptors();
			foreach (IIdentifier identifier in identifiers)
			{
				foreach (ITypeDescriptor typeDescriptor in typeDescriptors)
				{
					if (!typeDescriptor.ContainsIdentifier)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs0"), new object[] { typeDescriptor }), typeDescriptor, "Identifier", ExceptionHelper.Instance);
					}
					if (typeDescriptor.GetIdentifier().Id == identifier.Id)
					{
						this.entityIdFieldTypeDescriptors.Add(typeDescriptor);
						base[typeDescriptor] = this.GetMinValue(typeDescriptor);
						if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "Associating Identifier with Id '", identifier.Id, "' with TypeDescriptor with Id '", typeDescriptor.Id, "' for LastIdFilter" }), new object[0]);
						}
					}
				}
			}
			if (this.entityIdFieldTypeDescriptors.Count != identifiers.Count)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs1"), new object[] { base.FilterValuesTDCount, identifiers.Count, identifiers.Count }), fd, "TypeDescriptors", ExceptionHelper.Instance);
			}
		}

		// Token: 0x1700A625 RID: 42533
		// (get) Token: 0x060209B1 RID: 133553 RVA: 0x00B52D50 File Offset: 0x00B50F50
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A626 RID: 42534
		public override object this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.filterIdValues;
			}
			set
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				IList<object> list = value as IList<object>;
				if (list != null)
				{
					this.SetValue(list);
					this.filterIdValues = list;
					return;
				}
				throw new ArgumentException("value");
			}
		}

		// Token: 0x060209B4 RID: 133556 RVA: 0x00B52DAA File Offset: 0x00B50FAA
		public override Type GetValueType()
		{
			return typeof(IList<object>);
		}

		// Token: 0x060209B5 RID: 133557 RVA: 0x00B52DB8 File Offset: 0x00B50FB8
		public void SetValue(IList<object> orderedSubIdentifierList)
		{
			if (orderedSubIdentifierList.Count != this.entityIdFieldTypeDescriptors.Count)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LastIdFilter_cs3"), new object[]
				{
					orderedSubIdentifierList.Count,
					this.entityIdFieldTypeDescriptors.Count
				}));
			}
			int num = 0;
			foreach (ITypeDescriptor typeDescriptor in this.entityIdFieldTypeDescriptors)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[]
					{
						"Setting LastIdFilter subidentifier ",
						num,
						" to '",
						orderedSubIdentifierList[num].ToString(),
						"'"
					}), new object[0]);
				}
				base[typeDescriptor] = orderedSubIdentifierList[num++];
			}
		}

		// Token: 0x060209B6 RID: 133558 RVA: 0x00B52ED4 File Offset: 0x00B510D4
		private object GetMinValue(ITypeDescriptor td)
		{
			object obj = null;
			Type dotNetType = td.GetParameter().TypeReflector.GetDotNetType(td);
			if (dotNetType.Equals(typeof(short)))
			{
				obj = short.MinValue;
			}
			else if (dotNetType.Equals(typeof(int)))
			{
				obj = int.MinValue;
			}
			else if (dotNetType.Equals(typeof(long)))
			{
				obj = long.MinValue;
			}
			else if (dotNetType.Equals(typeof(byte)))
			{
				obj = 0;
			}
			else if (dotNetType.Equals(typeof(ushort)))
			{
				obj = 0;
			}
			else if (dotNetType.Equals(typeof(uint)))
			{
				obj = 0U;
			}
			else if (dotNetType.Equals(typeof(ulong)))
			{
				obj = 0UL;
			}
			else if (dotNetType.Equals(typeof(double)))
			{
				obj = double.MinValue;
			}
			else if (dotNetType.Equals(typeof(float)))
			{
				obj = float.MinValue;
			}
			else if (dotNetType.Equals(typeof(decimal)))
			{
				obj = decimal.MinValue;
			}
			else if (dotNetType.Equals(typeof(string)))
			{
				obj = "";
			}
			else if (dotNetType.Equals(typeof(DateTime)))
			{
				obj = DateTime.MinValue;
			}
			else if (dotNetType.Equals(typeof(bool)))
			{
				obj = false;
			}
			return obj;
		}

		// Token: 0x0401A9DA RID: 109018
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection entityIdFieldTypeDescriptors;

		// Token: 0x0401A9DB RID: 109019
		private IList<object> filterIdValues;
	}
}
