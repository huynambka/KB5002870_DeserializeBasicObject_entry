using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SecureStoreProviderFactory
{
	public static ISecureStoreProvider Create()
	{
		ULS.SendTraceTag(1701604920u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Entering SecureStoreProviderFactory.Create");
		try
		{
			GetDefaultSecureStoreProviderName(out var typeName);
			if (string.IsNullOrEmpty(typeName))
			{
				ULS.SendTraceTag(1701604921u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "No valid default ISecureStoreProvider info is available. Creating Microsoft.Office.SecureStoreService.Server.SecureStoreProvider");
				return (ISecureStoreProvider)(object)new SecureStoreProvider();
			}
			ULS.SendTraceTag(1701605168u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Creating default ISecureStoreProvider. Provider type name={0}.", new object[1] { typeName }));
			return CreateInternal(typeName);
		}
		finally
		{
			ULS.SendTraceTag(1701605169u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Leaving SecureStoreProviderFactory.Create");
		}
	}

	internal static void ClearDefaultSecureStoreProvider()
	{
		ULS.SendTraceTag(1701605170u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Entering SecureStoreProviderFactory.ClearDefaultSecureStoreProvider");
		try
		{
			SecureStoreProviderTypePersistedObject secureStoreProviderTypePersistedObject = GetSecureStoreProviderTypePersistedObject(create: true);
			secureStoreProviderTypePersistedObject.ProviderAssemblyQualifiedTypeName = null;
			((SPPersistedObject)secureStoreProviderTypePersistedObject).Update();
			ULS.SendTraceTag(1701605171u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cleared the default secure store provider.");
		}
		finally
		{
			ULS.SendTraceTag(1701605172u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Leaving SecureStoreProviderFactory.ClearDefaultSecureStoreProvider");
		}
	}

	internal static void SetDefaultSecureStoreProvider(string assemblyQualifiedTypeName)
	{
		ULS.SendTraceTag(1701605173u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Entering SecureStoreProviderFactory.SetDefaultSecureStoreProvider");
		try
		{
			if (!string.IsNullOrEmpty(assemblyQualifiedTypeName))
			{
				ValidateType(assemblyQualifiedTypeName);
				SecureStoreProviderTypePersistedObject secureStoreProviderTypePersistedObject = GetSecureStoreProviderTypePersistedObject(create: true);
				secureStoreProviderTypePersistedObject.ProviderAssemblyQualifiedTypeName = assemblyQualifiedTypeName;
				((SPPersistedObject)secureStoreProviderTypePersistedObject).Update();
				ULS.SendTraceTag(1701605175u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Changed the default secure store provider to - Type={0}", new object[1] { assemblyQualifiedTypeName }));
				return;
			}
			ULS.SendTraceTag(1701605174u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "TypeName name is null or empty");
			throw new ArgumentException(Resources.ResourceManager.GetString("Sss_ParameterNullOrEmpty"), "typeName");
		}
		finally
		{
			ULS.SendTraceTag(1701605176u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Leaving SecureStoreProviderFactory.SetDefaultSecureStoreProvider");
		}
	}

	internal static void GetDefaultSecureStoreProviderName(out string typeName)
	{
		ULS.SendTraceTag(1701605177u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Entering SecureStoreProviderFactory.GetDefaultSecureStoreProviderName");
		try
		{
			typeName = null;
			SecureStoreProviderTypePersistedObject secureStoreProviderTypePersistedObject = GetSecureStoreProviderTypePersistedObject(create: false);
			if ((SPPersistedObject)(object)secureStoreProviderTypePersistedObject != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1701605424u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecureStoreProviderTypePersistedObject is not null");
				typeName = secureStoreProviderTypePersistedObject.ProviderAssemblyQualifiedTypeName;
			}
		}
		finally
		{
			ULS.SendTraceTag(1701605425u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Leaving SecureStoreProviderFactory.GetDefaultSecureStoreProviderName");
		}
	}

	private static ISecureStoreProvider CreateInternal(string assemblyQualifiedTypeName)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		Type type = null;
		try
		{
			type = Type.GetType(assemblyQualifiedTypeName, throwOnError: true);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1701605426u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToLoadType"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex);
		}
		catch (TargetInvocationException ex2)
		{
			ULS.SendTraceTag(1701605427u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex2.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToLoadType"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex2);
		}
		catch (TypeLoadException ex3)
		{
			ULS.SendTraceTag(1701605428u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex3.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToLoadType"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex3);
		}
		if (type == null)
		{
			ULS.SendTraceTag(1701605429u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToLoadType"), new object[1] { assemblyQualifiedTypeName }));
		}
		try
		{
			object obj = Activator.CreateInstance(type);
			ISecureStoreProvider val = (ISecureStoreProvider)((obj is ISecureStoreProvider) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(1701605430u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to load the ISecureStoreProvider type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
				throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToLoadType"), new object[1] { assemblyQualifiedTypeName }));
			}
			return val;
		}
		catch (MissingMethodException ex4)
		{
			ULS.SendTraceTag(1701605431u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex4.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex4);
		}
		catch (TypeLoadException ex5)
		{
			ULS.SendTraceTag(1701605432u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex5.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex5);
		}
		catch (FileNotFoundException ex6)
		{
			ULS.SendTraceTag(1701605433u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex6.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex6);
		}
		catch (MemberAccessException ex7)
		{
			ULS.SendTraceTag(1701605680u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex7.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex7);
		}
		catch (TargetInvocationException ex8)
		{
			ULS.SendTraceTag(1701605681u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex8.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex8);
		}
		catch (InvalidComObjectException ex9)
		{
			ULS.SendTraceTag(1701605682u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex9.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex9);
		}
		catch (NotSupportedException ex10)
		{
			ULS.SendTraceTag(1701605683u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex10.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex10);
		}
		catch (BadImageFormatException ex11)
		{
			ULS.SendTraceTag(1701605684u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex11.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex11);
		}
		catch (FileLoadException ex12)
		{
			ULS.SendTraceTag(1701605685u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex12.ToString()
			}));
			throw new SecureStoreException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ProviderFactory_UnableToCrearteProvider"), new object[1] { assemblyQualifiedTypeName }), (Exception)ex12);
		}
	}

	private static void ValidateType(string assemblyQualifiedTypeName)
	{
		CreateInternal(assemblyQualifiedTypeName);
	}

	private static SecureStoreProviderTypePersistedObject GetSecureStoreProviderTypePersistedObject(bool create)
	{
		SPFarm val = null;
		val = SPFarm.Local;
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1701605686u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unbale to get SPFarm.Local in SecureStoreProviderFactory.SetDefaultSecureStoreProvider");
			throw new SecureStoreServiceException(Resources.ResourceManager.GetString("ProviderFactory_UnableToGetLocalFarm"));
		}
		SecureStoreProviderTypePersistedObject secureStoreProviderTypePersistedObject = val.GetObject(new Guid("39B2A8E2-269E-43ba-89DF-F54428E6E6DE")) as SecureStoreProviderTypePersistedObject;
		if ((SPPersistedObject)(object)secureStoreProviderTypePersistedObject == (SPPersistedObject)null && create)
		{
			secureStoreProviderTypePersistedObject = new SecureStoreProviderTypePersistedObject("SecureStoreProviderTypePersistedObject", (SPPersistedObject)(object)val, new Guid("39B2A8E2-269E-43ba-89DF-F54428E6E6DE"));
		}
		return secureStoreProviderTypePersistedObject;
	}
}
