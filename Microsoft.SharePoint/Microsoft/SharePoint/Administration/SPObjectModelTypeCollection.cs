using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000957 RID: 2391
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPObjectModelTypeCollection : SPAutoSerializingObject, IEnumerable<SPObjectModelType>, IEnumerable
	{
		// Token: 0x17001C03 RID: 7171
		// (get) Token: 0x0600631E RID: 25374 RVA: 0x002EA2D0 File Offset: 0x002E84D0
		private Dictionary<Guid, SPObjectModelType> Types
		{
			get
			{
				Dictionary<Guid, SPObjectModelType> dictionary = this.m_types;
				if (dictionary == null)
				{
					dictionary = new Dictionary<Guid, SPObjectModelType>();
					this.m_types = dictionary;
				}
				return dictionary;
			}
		}

		// Token: 0x17001C04 RID: 7172
		// (get) Token: 0x0600631F RID: 25375 RVA: 0x002EA2F5 File Offset: 0x002E84F5
		internal bool HasMethods
		{
			get
			{
				this.EnsureInitHasFlags();
				return this.m_hasMethods;
			}
		}

		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x06006320 RID: 25376 RVA: 0x002EA303 File Offset: 0x002E8503
		internal bool HasGetProperties
		{
			get
			{
				this.EnsureInitHasFlags();
				return this.m_hasGetProperties;
			}
		}

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x06006321 RID: 25377 RVA: 0x002EA311 File Offset: 0x002E8511
		internal bool HasSetProperties
		{
			get
			{
				this.EnsureInitHasFlags();
				return this.m_hasSetProperties;
			}
		}

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x06006322 RID: 25378 RVA: 0x002EA31F File Offset: 0x002E851F
		public int Count
		{
			get
			{
				return this.Types.Count;
			}
		}

		// Token: 0x17001C08 RID: 7176
		public SPObjectModelType this[Type type]
		{
			get
			{
				Guid serverTypeId = SPObjectModelTypeCollection.GetServerTypeId(type);
				return this[serverTypeId];
			}
		}

		// Token: 0x17001C09 RID: 7177
		public SPObjectModelType this[Guid typeId]
		{
			get
			{
				Dictionary<Guid, SPObjectModelType> types = this.Types;
				SPObjectModelType spobjectModelType = null;
				if (types.TryGetValue(typeId, out spobjectModelType))
				{
					return spobjectModelType;
				}
				return null;
			}
		}

		// Token: 0x06006325 RID: 25381 RVA: 0x002EA36C File Offset: 0x002E856C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPObjectModelType> IEnumerable<SPObjectModelType>.GetEnumerator()
		{
			return this.Types.Values.GetEnumerator();
		}

		// Token: 0x06006326 RID: 25382 RVA: 0x002EA383 File Offset: 0x002E8583
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Types.Values.GetEnumerator();
		}

		// Token: 0x06006327 RID: 25383 RVA: 0x002EA39A File Offset: 0x002E859A
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.InitHasFlags();
		}

		// Token: 0x06006328 RID: 25384 RVA: 0x002EA3A8 File Offset: 0x002E85A8
		private void EnsureInitHasFlags()
		{
			if (!this.m_flagsInited)
			{
				this.InitHasFlags();
			}
		}

		// Token: 0x06006329 RID: 25385 RVA: 0x002EA3B8 File Offset: 0x002E85B8
		private void InitHasFlags()
		{
			Dictionary<Guid, SPObjectModelType> types = this.m_types;
			this.m_hasGetProperties = false;
			this.m_hasSetProperties = false;
			this.m_hasMethods = false;
			if (types != null)
			{
				foreach (SPObjectModelType spobjectModelType in types.Values)
				{
					if (!this.m_hasGetProperties && spobjectModelType.GetProperties.Count > 0)
					{
						this.m_hasGetProperties = true;
					}
					if (!this.m_hasSetProperties && spobjectModelType.SetProperties.Count > 0)
					{
						this.m_hasSetProperties = true;
					}
					if (!this.m_hasMethods && spobjectModelType.Methods.Count > 0)
					{
						this.m_hasMethods = true;
					}
				}
			}
			this.m_flagsInited = true;
		}

		// Token: 0x0600632A RID: 25386 RVA: 0x002EA484 File Offset: 0x002E8684
		public void Add(Type type, string member)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(member))
			{
				throw new ArgumentNullException("member");
			}
			Guid serverTypeId = SPObjectModelTypeCollection.GetServerTypeId(type);
			Dictionary<Guid, SPObjectModelType> types = this.Types;
			SPObjectModelType spobjectModelType = null;
			if (!types.TryGetValue(serverTypeId, out spobjectModelType) || spobjectModelType == null)
			{
				spobjectModelType = new SPObjectModelType();
			}
			spobjectModelType.FullName = type.FullName;
			if (member.StartsWith("get_"))
			{
				string text = member.Substring("get_".Length);
				if (!SPObjectModelTypeCollection.IsClientPropertyDefined(type, text, true))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629105U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				if (!spobjectModelType.GetProperties.Contains(text))
				{
					spobjectModelType.GetProperties.Add(text);
				}
			}
			else if (member.StartsWith("set_"))
			{
				string text2 = member.Substring("set_".Length);
				if (!SPObjectModelTypeCollection.IsClientPropertyDefined(type, text2, false))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629109U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				if (!spobjectModelType.SetProperties.Contains(text2))
				{
					spobjectModelType.SetProperties.Add(text2);
				}
			}
			else
			{
				if (!SPObjectModelTypeCollection.IsClientMethodDefined(type, member))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629110U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				if (!spobjectModelType.Methods.Contains(member))
				{
					spobjectModelType.Methods.Add(member);
				}
			}
			types[serverTypeId] = spobjectModelType;
			this.InitHasFlags();
		}

		// Token: 0x0600632B RID: 25387 RVA: 0x002EA608 File Offset: 0x002E8808
		public void Remove(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Guid serverTypeId = SPObjectModelTypeCollection.GetServerTypeId(type);
			Dictionary<Guid, SPObjectModelType> types = this.Types;
			types.Remove(serverTypeId);
			this.InitHasFlags();
		}

		// Token: 0x0600632C RID: 25388 RVA: 0x002EA648 File Offset: 0x002E8848
		public void Remove(Type type, string member)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (string.IsNullOrEmpty(member))
			{
				throw new ArgumentNullException("member");
			}
			Guid serverTypeId = SPObjectModelTypeCollection.GetServerTypeId(type);
			SPObjectModelType spobjectModelType = null;
			Dictionary<Guid, SPObjectModelType> types = this.Types;
			if (types.TryGetValue(serverTypeId, out spobjectModelType) && spobjectModelType != null)
			{
				if (member.StartsWith("get_"))
				{
					string text = member.Substring("get_".Length);
					if (!SPObjectModelTypeCollection.IsClientPropertyDefined(type, text, true))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(895629111U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
					}
					spobjectModelType.GetProperties.Remove(text);
				}
				else if (member.StartsWith("set_"))
				{
					string text2 = member.Substring("set_".Length);
					if (!SPObjectModelTypeCollection.IsClientPropertyDefined(type, text2, false))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(895629112U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
					}
					spobjectModelType.SetProperties.Remove(text2);
				}
				else
				{
					if (!SPObjectModelTypeCollection.IsClientMethodDefined(type, member))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(895629113U, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
					}
					spobjectModelType.Methods.Remove(member);
				}
				if (spobjectModelType.Methods.Count == 0 && spobjectModelType.GetProperties.Count == 0 && spobjectModelType.SetProperties.Count == 0)
				{
					types.Remove(serverTypeId);
				}
			}
			this.InitHasFlags();
		}

		// Token: 0x0600632D RID: 25389 RVA: 0x002EA7B9 File Offset: 0x002E89B9
		public void RemoveAll()
		{
			this.m_types = null;
			this.InitHasFlags();
		}

		// Token: 0x0600632E RID: 25390 RVA: 0x002EA7C8 File Offset: 0x002E89C8
		private static Guid GetServerTypeId(Type type)
		{
			ClientCallableTypeAttribute clientCallableTypeAttribute = (ClientCallableTypeAttribute)Attribute.GetCustomAttribute(type, typeof(ClientCallableTypeAttribute));
			if (clientCallableTypeAttribute == null || string.IsNullOrEmpty(clientCallableTypeAttribute.ServerTypeId) || clientCallableTypeAttribute.ValueObject)
			{
				throw new SPException(SPResource.GetString("NotClientCallableClientObject", new object[] { type.FullName }));
			}
			return new Guid(clientCallableTypeAttribute.ServerTypeId);
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x002EA830 File Offset: 0x002E8A30
		private static bool IsClientPropertyDefined(Type type, string propName, bool isGet)
		{
			BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			foreach (PropertyInfo propertyInfo in type.GetProperties(bindingFlags))
			{
				if (!propertyInfo.IsSpecialName && propertyInfo.GetIndexParameters().Length <= 0)
				{
					foreach (Attribute attribute in Attribute.GetCustomAttributes(propertyInfo, true))
					{
						ClientCallableAttribute clientCallableAttribute = attribute as ClientCallableAttribute;
						if (clientCallableAttribute != null && (clientCallableAttribute.Name == propName || (string.IsNullOrEmpty(clientCallableAttribute.Name) && propName == propertyInfo.Name)))
						{
							bool flag;
							if ((isGet && propertyInfo.CanRead) || (!isGet && propertyInfo.CanWrite))
							{
								flag = true;
							}
							else
							{
								flag = false;
							}
							return flag;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06006330 RID: 25392 RVA: 0x002EA8F8 File Offset: 0x002E8AF8
		private static bool IsClientMethodDefined(Type type, string methodName)
		{
			ClientCallableTypeAttribute clientCallableTypeAttribute = (ClientCallableTypeAttribute)Attribute.GetCustomAttribute(type, typeof(ClientCallableTypeAttribute));
			if (clientCallableTypeAttribute == null)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(clientCallableTypeAttribute.GetExpandoFieldValueMethodName) && methodName == "GetFieldValue")
			{
				return true;
			}
			BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			foreach (MethodInfo methodInfo in type.GetMethods(bindingFlags))
			{
				foreach (Attribute attribute in Attribute.GetCustomAttributes(methodInfo, true))
				{
					ClientCallableAttribute clientCallableAttribute = attribute as ClientCallableAttribute;
					if (clientCallableAttribute != null && (clientCallableAttribute.Name == methodName || (string.IsNullOrEmpty(clientCallableAttribute.Name) && methodName == methodInfo.Name)))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04003B4D RID: 15181
		private const string GetPrefix = "get_";

		// Token: 0x04003B4E RID: 15182
		private const string SetPrefix = "set_";

		// Token: 0x04003B4F RID: 15183
		[Persisted]
		private Dictionary<Guid, SPObjectModelType> m_types;

		// Token: 0x04003B50 RID: 15184
		private bool m_hasMethods;

		// Token: 0x04003B51 RID: 15185
		private bool m_hasGetProperties;

		// Token: 0x04003B52 RID: 15186
		private bool m_hasSetProperties;

		// Token: 0x04003B53 RID: 15187
		private bool m_flagsInited;
	}
}
