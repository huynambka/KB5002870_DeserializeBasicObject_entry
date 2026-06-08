using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly
{
	// Token: 0x020037A3 RID: 14243
	internal class DotNetAssemblyConnectionManager : AbstractConnectionManager
	{
		// Token: 0x06020FBE RID: 135102 RVA: 0x00B6E2BA File Offset: 0x00B6C4BA
		static DotNetAssemblyConnectionManager()
		{
			BdcSoapHttpClientProtocol.ExtensionType = typeof(BdcSoapClientProtocolExtension);
			BdcSoapHttpClientProtocol.ThrottledWebResponseType = typeof(ThrottledWebResponse);
		}

		// Token: 0x06020FC0 RID: 135104 RVA: 0x00B6E2ED File Offset: 0x00B6C4ED
		public override void Initialize(ILobSystemInstance lsi)
		{
			if (lsi == null)
			{
				throw new ArgumentNullException("lsi");
			}
			base.Initialize(lsi);
			this.lobSystemInstance = lsi;
			this.assemblyResolver = new DependentAssemblyResolver(lsi.GetLobSystem());
		}

		// Token: 0x06020FC1 RID: 135105 RVA: 0x00B6E31C File Offset: 0x00B6C51C
		public override object GetConnection()
		{
			LobSystemInstanceRuntime.EnsureBdcIsUnPartitioned(this.lobSystemInstance);
			object obj2;
			if (!this.IsLobSystemPortConnection())
			{
				lock (this.syncRoot)
				{
					if (this.entityObjectsCache == null)
					{
						this.entityObjectsCache = new Dictionary<IEntity, object>(2);
					}
					this.nonPortConnectionCount++;
				}
				ULS.SendTraceTag(963998003U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Will return connection for the dot net assembly associated with LobSystem.");
				obj2 = this.GetDotNetAssemblyForLobSystem();
			}
			else
			{
				obj2 = this.GetPortObject();
			}
			base.IncrementPool();
			this.assemblyResolver.Initialize();
			return obj2;
		}

		// Token: 0x06020FC2 RID: 135106 RVA: 0x00B6E3C8 File Offset: 0x00B6C5C8
		public override void CloseConnection(object conn)
		{
			ULS.SendTraceTag(963998005U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing connection.");
			try
			{
				IDisposable disposable = conn as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				if (!this.IsLobSystemPortConnection())
				{
					lock (this.syncRoot)
					{
						if (--this.nonPortConnectionCount == 0)
						{
							foreach (object obj2 in this.entityObjectsCache.Values)
							{
								disposable = obj2 as IDisposable;
								if (disposable != null)
								{
									disposable.Dispose();
								}
							}
							this.entityObjectsCache.Clear();
						}
					}
				}
			}
			finally
			{
				base.DecrementPool();
				this.assemblyResolver.Release();
			}
		}

		// Token: 0x06020FC3 RID: 135107 RVA: 0x00B6E4C4 File Offset: 0x00B6C6C4
		internal object GetEntityObject(IEntity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			string text = entity.GetProperties()["Class"].ToString();
			ULS.SendTraceTag(963998006U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Resolving entity object with the Type '{0}'", new object[] { text });
			object obj2;
			lock (this.syncRoot)
			{
				if (this.entityObjectsCache == null)
				{
					this.entityObjectsCache = new Dictionary<IEntity, object>(2);
				}
				if (this.entityObjectsCache.ContainsKey(entity))
				{
					obj2 = this.entityObjectsCache[entity];
				}
				else
				{
					Type type = null;
					try
					{
						type = DotNetTypeReflector.Instance.ResolveDotNetType(text, this.lobSystemInstance.GetLobSystem());
					}
					catch (TypeLoadException ex)
					{
						ULS.SendTraceTag(963998007U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unable to load type with the name '{0}', exception thrown : {1}", new object[]
						{
							text,
							ex.ToString()
						});
					}
					if (type == null)
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs1"), new object[]
						{
							entity.Name,
							"Class",
							entity.GetProperties()["Class"]
						}));
					}
					ULS.SendTraceTag(963998008U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating entity object of Type '{0}'", new object[] { text });
					object obj3 = null;
					try
					{
						obj3 = Activator.CreateInstance(type);
					}
					catch (TargetInvocationException ex2)
					{
						if (ex2.InnerException != null)
						{
							throw ex2.InnerException;
						}
						throw;
					}
					catch (MissingMethodException)
					{
						throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs6"), new object[] { text, "Class", entity.Name }));
					}
					this.entityObjectsCache.Add(entity, obj3);
					obj2 = obj3;
				}
			}
			return obj2;
		}

		// Token: 0x06020FC4 RID: 135108 RVA: 0x00B6E714 File Offset: 0x00B6C914
		internal Assembly GetDotNetAssemblyForLobSystem()
		{
			if (this.lobSystemDotNetAssembly == null)
			{
				lock (this.syncRoot)
				{
					if (this.lobSystemDotNetAssembly == null)
					{
						ILobSystem lobSystem = this.lobSystemInstance.GetLobSystem();
						INamespacedEntityDictionaryDictionary entities = lobSystem.GetEntities();
						Assembly assembly = null;
						foreach (INamedEntityDictionary namedEntityDictionary in entities.Values)
						{
							foreach (IEntity entity in namedEntityDictionary.Values)
							{
								Assembly classObjectAssemblyIfGaced = this.GetClassObjectAssemblyIfGaced(entity);
								if (classObjectAssemblyIfGaced != null)
								{
									if (assembly != null && assembly != classObjectAssemblyIfGaced)
									{
										throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs5"), new object[]
										{
											this.lobSystemInstance.Name,
											lobSystem.Name
										}));
									}
									assembly = classObjectAssemblyIfGaced;
								}
							}
						}
						if (assembly == null)
						{
							this.lobSystemDotNetAssembly = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystem);
						}
						else
						{
							this.lobSystemDotNetAssembly = assembly;
						}
					}
				}
			}
			return this.lobSystemDotNetAssembly;
		}

		// Token: 0x06020FC5 RID: 135109 RVA: 0x00B6E8C0 File Offset: 0x00B6CAC0
		internal bool IsProxyExtensionObjectConnection()
		{
			return this.lobSystemInstance.GetProperties().ContainsKey("WebServicePortProxyType");
		}

		// Token: 0x06020FC6 RID: 135110 RVA: 0x00B6E8D7 File Offset: 0x00B6CAD7
		internal bool IsLobSystemPortConnection()
		{
			return this.lobSystemInstance.GetProperties().ContainsKey("LobSystemPortType") || this.IsProxyExtensionObjectConnection();
		}

		// Token: 0x06020FC7 RID: 135111 RVA: 0x00B6E8F8 File Offset: 0x00B6CAF8
		private object GetPortObject()
		{
			object obj = null;
			string text = null;
			if (!this.lobSystemInstance.GetProperties().ContainsKey("LobSystemPortType") && this.lobSystemInstance.GetProperties().ContainsKey("WebServicePortProxyType"))
			{
				text = SystemType.WebService.ToString();
			}
			else
			{
				text = this.lobSystemInstance.GetProperties()["LobSystemPortType"] as string;
			}
			ULS.SendTraceTag(1634561328U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Port object to be resolved for object of Type '{0}'.", new object[] { text });
			bool flag = true;
			try
			{
				SystemType systemType = (SystemType)Enum.Parse(typeof(SystemType), text);
				SystemType systemType2 = systemType;
				if (systemType2 != SystemType.WebService)
				{
					if (systemType2 != SystemType.Wcf)
					{
						flag = false;
					}
					else
					{
						obj = WcfConnectionManager.GetPortObject(this.GetDotNetAssemblyForLobSystem(), this.lobSystemInstance);
					}
				}
				else
				{
					obj = this.GetBdcSoapClientProtocolExtensionObject();
				}
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			if (!flag)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs4"), new object[] { "LobSystemPortType", text }));
			}
			return obj;
		}

		// Token: 0x06020FC8 RID: 135112 RVA: 0x00B6EA20 File Offset: 0x00B6CC20
		private object GetBdcSoapClientProtocolExtensionObject()
		{
			Type type = this.GetDotNetAssemblyForLobSystem().GetType(this.lobSystemInstance.GetProperties()["WebServicePortProxyType"].ToString());
			if (type == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs2"), new object[]
				{
					this.lobSystemInstance.Name,
					"WebServicePortProxyType",
					this.lobSystemInstance.GetProperties()["WebServicePortProxyType"]
				}));
			}
			object obj;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (TargetInvocationException ex)
			{
				if (ex.InnerException != null)
				{
					throw ex.InnerException;
				}
				throw;
			}
			BdcSoapHttpClientProtocol bdcSoapHttpClientProtocol = obj as BdcSoapHttpClientProtocol;
			if (bdcSoapHttpClientProtocol == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs3"), new object[]
				{
					this.lobSystemInstance.Name,
					"WebServicePortProxyType",
					this.lobSystemInstance.GetProperties()["WebServicePortProxyType"],
					typeof(BdcSoapHttpClientProtocol).FullName
				}));
			}
			bdcSoapHttpClientProtocol.LobSystemInstance = this.lobSystemInstance;
			return bdcSoapHttpClientProtocol;
		}

		// Token: 0x06020FC9 RID: 135113 RVA: 0x00B6EB68 File Offset: 0x00B6CD68
		private Assembly GetClassObjectAssemblyIfGaced(IEntity entity)
		{
			if (entity == null)
			{
				throw new ArgumentException("entity");
			}
			if (!entity.GetProperties().ContainsKey("Class"))
			{
				ULS.SendTraceTag(1701143346U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Entity {0} does not contain {1} property.", new object[] { entity.Name, "Class" });
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs1"), new object[]
				{
					entity.Name,
					"Class",
					SystemType.DotNetAssembly.ToString()
				}));
			}
			string text = entity.GetProperties()["Class"].ToString();
			IList<string> list = Microsoft.BusinessData.Infrastructure.Util.Split(',', text);
			if (list.Count == 2)
			{
				return null;
			}
			Type type = Type.GetType(text, false);
			if (type == null)
			{
				ULS.SendTraceTag(1651127088U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Unable to load type with the name '{0}'", new object[] { text });
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs1"), new object[]
				{
					entity.Name,
					"Class",
					entity.GetProperties()["Class"]
				}));
			}
			return type.Assembly;
		}

		// Token: 0x0401ABE4 RID: 109540
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401ABE5 RID: 109541
		private Dictionary<IEntity, object> entityObjectsCache;

		// Token: 0x0401ABE6 RID: 109542
		private object syncRoot = new object();

		// Token: 0x0401ABE7 RID: 109543
		private Assembly lobSystemDotNetAssembly;

		// Token: 0x0401ABE8 RID: 109544
		private DependentAssemblyResolver assemblyResolver;

		// Token: 0x0401ABE9 RID: 109545
		private int nonPortConnectionCount;
	}
}
