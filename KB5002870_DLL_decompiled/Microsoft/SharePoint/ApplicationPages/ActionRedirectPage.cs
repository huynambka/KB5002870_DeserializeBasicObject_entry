using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ActionRedirectPage : LayoutsPageBase
{
	public const string ParentEntityNamespaceParameterName = "ParentEntityNamespace";

	public const string ParentEntityNameParameterName = "ParentEntityName";

	public const string ParentLobSystemInstanceNameParameterName = "ParentLobSystemInstanceName";

	public const string ParentSpecificFinderNameParameterName = "ParentSpecificFinderName";

	public const string ParentAssociationNameParameterName = "ParentAssociationName";

	public const string EntityNameParameterName = "EntityName";

	public const string EntityNamespaceParameterName = "EntityNamespace";

	public const string LobSystemInstanceNameParameterName = "LOBSystemInstanceName";

	public const string ActionNameParameterName = "ActionName";

	public const string ItemIdParameterName = "ItemID";

	public const string UseFileBackedMetadataCatalogParameterName = "UseFileBackedMetadataCatalog";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_063d: Expected O, but got Unknown
		//IL_0724: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Invalid comparison between Unknown and I4
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Invalid comparison between Unknown and I4
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Invalid comparison between Unknown and I4
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ParentEntityNamespace");
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ParentEntityName");
			string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ParentLobSystemInstanceName");
			string value4 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ParentSpecificFinderName");
			string value5 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ParentAssociationName");
			string value6 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "EntityNamespace");
			string value7 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "EntityName");
			string value8 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ActionName");
			string value9 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "LOBSystemInstanceName");
			string value10 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ItemID");
			string value11 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "UseFileBackedMetadataCatalog");
			if (string.IsNullOrEmpty(value6))
			{
				ULS.SendTraceTag(1668178738u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Missing or invalid Entity Namespace - the target Entity cannot be identified.");
				SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_MissingEntityNamespace", new object[0]));
				return;
			}
			if (string.IsNullOrEmpty(value7))
			{
				ULS.SendTraceTag(1668178739u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Missing or invalid Entity Name - the target Entity cannot be identified.");
				SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_MissingEntityName", new object[0]));
				return;
			}
			IMetadataCatalog val = null;
			IEntity val2 = null;
			IEntity val3 = null;
			IAction val4 = null;
			string text = null;
			bool result = false;
			if (!string.IsNullOrEmpty(value11) && !bool.TryParse(value11, out result))
			{
				ULS.SendTraceTag(1065728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: The UseFileBackedMetadataCatalog parameter has an invalid value '{0}'", new object[1] { value11 });
				SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_InvalidParameterValue", new object[2] { "UseFileBackedMetadataCatalog", value11 }));
			}
			try
			{
				if (result)
				{
					val = BdcClientUtil.GetFileBackedMetadataCatalog(SPContext.Current.Web, (string)null);
					INamedLobSystemDictionary lobSystems = val.GetLobSystems("*");
					foreach (ILobSystem value12 in ((IReadOnlyDictionary<string, ILobSystem>)(object)lobSystems).Values)
					{
						if ((int)((ILobSystemStruct)value12).SystemType == 9 || (int)((ILobSystemStruct)value12).SystemType == 2 || (int)((ILobSystemStruct)value12).SystemType == 6)
						{
							ULS.SendTraceTag(577573015u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: DotNetAssembly/WebService/Custom system type is not supported in FileBackedMetadataCatalog ActionRedirect.");
							SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
						}
					}
				}
				else
				{
					val = BdcClientUtil.MetadataCatalog;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668178740u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Could not obtain BDC Catalog. " + ex.ToString());
				SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_CouldNotObtainBDCCatalog", new object[0]));
			}
			if (val != null)
			{
				try
				{
					val3 = BdcClientUtil.GetEntity(val, value6, value7);
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(1668178741u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Could not obtain Entity from the BDC Catalog. " + ex2.ToString());
					SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_CouldNotObtainEntity", new object[0]));
				}
			}
			if (val3 != null)
			{
				bool flag = !string.IsNullOrEmpty(value8);
				if (!flag && !((IDataClass)val3).ContainsDefaultAction())
				{
					ULS.SendTraceTag(1668178742u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: No ActionName was specified and the Entity does not have a default action.");
					SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_EntityDoesNotHaveTheRequestedDefaultAction", new object[0]));
				}
				else if (!flag)
				{
					val4 = ((IDataClass)val3).GetDefaultAction();
				}
				else
				{
					INamedActionDictionary actions = ((IDataClass)val3).GetActions();
					if (!((IReadOnlyDictionary<string, IAction>)(object)actions).ContainsKey(value8))
					{
						ULS.SendTraceTag(1668178743u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: No Action with the specified ActionName does not exist in the specified Entity");
						SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_EntityDoesNotContainTheRequestedAction", new object[0]));
					}
					else
					{
						val4 = ((IReadOnlyDictionary<string, IAction>)(object)actions)[value8];
					}
				}
			}
			if (val4 != null)
			{
				if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)val4.GetActionParameters()).Count == 0)
				{
					text = val4.Url;
				}
				else if (string.IsNullOrEmpty(value10))
				{
					ULS.SendTraceTag(1668178744u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Missing or invalid ItemId was provided - the target Entity instance cannot be identified.");
					SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_MissingItemId", new object[0]));
				}
				else if (string.IsNullOrEmpty(value9))
				{
					ULS.SendTraceTag(1668178745u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Missing or invalid LobSystemInstanceName was provided - the target Entity instance cannot be identified.");
					SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_MissingLobSystemInstanceName", new object[0]));
				}
				else
				{
					object[] array = null;
					if (!EntityInstanceIdEncoder.IsEncodedIdentifier(value10))
					{
						ULS.SendTraceTag(1668178992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: The passed in identifier is not properly encoded.");
						SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_ImproperlyEncodedIdentifier", new object[0]));
					}
					else
					{
						array = EntityInstanceIdEncoder.DecodeEntityInstanceId(value10);
						INamedLobSystemInstanceDictionary lobSystemInstances = ((IDataClass)val3).GetLobSystem().GetLobSystemInstances();
						if (!((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).ContainsKey(value9))
						{
							ULS.SendTraceTag(1668178993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: LobSystemInstance could not be found for the specified LobSystemInstanceName.");
							SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_LobSystemInstanceNotFound", new object[0]));
						}
						else
						{
							IEntityInstance val5 = null;
							ILobSystemInstance val6 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances)[value9];
							if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value3) && !string.IsNullOrEmpty(value4) && !string.IsNullOrEmpty(value5))
							{
								IEntityInstance val7 = null;
								try
								{
									val2 = BdcClientUtil.GetEntity(val, value, value2);
								}
								catch (ArgumentException ex3)
								{
									ULS.SendTraceTag(1731492456u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Could not obtain ParentEntity from the BDC Catalog. " + ex3.ToString());
									SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
								}
								if (val2 != null)
								{
									IAssociation val8 = null;
									if (!((IReadOnlyDictionary<string, IAssociation>)(object)val2.GetSourceAssociations()).TryGetValue(value5, ref val8))
									{
										((IReadOnlyDictionary<string, IAssociation>)(object)val2.GetDestinationAssociations()).TryGetValue(value5, ref val8);
									}
									if (val8 == null)
									{
										ULS.SendTraceTag(1731492457u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Could not obtain ParentAssociation from the ParentEntity.");
										SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
									}
									else
									{
										INamedLobSystemInstanceDictionary lobSystemInstances2 = ((IDataClass)val2).GetLobSystem().GetLobSystemInstances();
										if (!((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances2).ContainsKey(value3))
										{
											ULS.SendTraceTag(1731492458u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: Parent LobSystemInstance could not be found for the specified ParentLobSystemInstanceName.");
											SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
										}
										else
										{
											ILobSystemInstance val9 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances2)[value3];
											IView specificFinderView = val2.GetSpecificFinderView(value4);
											if (specificFinderView == null)
											{
												ULS.SendTraceTag(1731492459u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: No specific finder view is available for the specified parent Entity and SpecificFinder.");
												SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
											}
											else
											{
												try
												{
													val7 = BdcClientUtil.FindEntity(val2, specificFinderView.Name, array, val9);
												}
												catch (AccessDeniedException ex4)
												{
													AccessDeniedException ex5 = ex4;
													ULS.SendTraceTag(1731492460u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: AccessDeniedException when reading the parent entity instance." + ((object)ex5).ToString());
													throw;
												}
												catch (Exception ex6)
												{
													ULS.SendTraceTag(1731492461u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "ActionRedirect: Exception when reading the parent entity instance" + ex6.ToString());
													throw;
												}
											}
										}
										if (val7 != null)
										{
											Identity associatedInstanceIdentity = val7.GetAssociatedInstanceIdentity(val8, val3);
											if (associatedInstanceIdentity == null)
											{
												ULS.SendTraceTag(1731492462u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "ActionRedirect: No associated entity instance");
												SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_NoAssociatedEntityInstance", new object[0]));
											}
											else
											{
												array = associatedInstanceIdentity.GetIdentifierValues();
											}
										}
									}
								}
							}
							IView defaultSpecificFinderView = val3.GetDefaultSpecificFinderView();
							if (defaultSpecificFinderView == null)
							{
								ULS.SendTraceTag(1668178994u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: No default specific finder view is available for the specified Entity.");
								SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
							}
							else
							{
								try
								{
									val5 = BdcClientUtil.FindEntity(val3, defaultSpecificFinderView.Name, array, val6);
								}
								catch (AccessDeniedException ex7)
								{
									AccessDeniedException ex8 = ex7;
									ULS.SendTraceTag(1668178995u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: AccessDeniedException when reading the entity instance." + ((object)ex8).ToString());
									throw;
								}
								catch (Exception ex9)
								{
									ULS.SendTraceTag(1668178996u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "ActionRedirect: Exception when reading the entity instance" + ex9.ToString());
									throw;
								}
							}
							if (val5 != null)
							{
								text = ((IInstance)val5).GetActionUrl(val4);
							}
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = BdcClientUtil.GetMappedUrl(text);
				text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
				if (!SPUtility.Redirect(text, (SPRedirectFlags)66, ((Control)(object)this).Context))
				{
					SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_IncorrectActionUrl", new object[0]));
				}
			}
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (Exception ex11)
		{
			ULS.SendTraceTag(1668178997u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)20, "ActionRedirect: An unexpected exception occurred while executing the specified Action. " + ex11.ToString());
			SPUtility.TransferToErrorPage(SPResource.GetString("ActionRedirector_UnknownError", new object[0]));
		}
	}
}
