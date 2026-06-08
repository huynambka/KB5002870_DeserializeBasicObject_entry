using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:EntityInstanceBuilder")]
public sealed class BusinessDataItemBuilder : WebPart, IEntityInstanceProvider, IDesignTimeHtmlProvider
{
	private ILobSystemInstance lobSystemInstance;

	private IEntity entity;

	private MessagePanel messagePanel;

	private object[] identifierValues;

	private IEntityInstance entityInstance;

	private bool? hasTimeBombExpired;

	private bool HasTimeBombExpired
	{
		get
		{
			if (!hasTimeBombExpired.HasValue)
			{
				hasTimeBombExpired = BdcUtility.HasTimeBombDetonatedForBdcWebParts();
			}
			return hasTimeBombExpired.Value;
		}
	}

	private object[] IdentifierValues
	{
		get
		{
			if (identifierValues == null)
			{
				if (HasTimeBombExpired)
				{
					string message = WCUtil.Text(htmlEncode: false, (LocStringId)7101);
					throw new InvalidOperationException(message);
				}
				if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)2)).Count <= 0)
				{
					string message2 = WCUtil.Text(false, (LocStringId)2189, ((IMetadataStruct)entity).Name);
					throw new InvalidOperationException(message2);
				}
				identifierValues = new object[entity.GetIdentifierCount()];
				int num = 0;
				Dictionary<string, IIdentifier> dictionary = new Dictionary<string, IIdentifier>();
				foreach (IIdentifier item in (IEnumerable<IIdentifier>)entity.GetIdentifiers())
				{
					dictionary.Add(((IMetadataStruct)item).Name, item);
				}
				if (((Control)(object)this).Page != null)
				{
					foreach (string key in dictionary.Keys)
					{
						string text = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)2, 0);
						if (text != null)
						{
							IIdentifier val = dictionary[key];
							identifierValues[val.OrdinalNumber] = text;
						}
					}
				}
				if (num < identifierValues.Length)
				{
					string text2 = null;
					if (((Control)(object)this).Page != null)
					{
						text2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Identity");
					}
					if (string.IsNullOrEmpty(text2))
					{
						SPWeb web = SPContext.Current.Web;
						text2 = web.AllProperties["EntityInstanceID"] as string;
					}
					if (!string.IsNullOrEmpty(text2))
					{
						object[] identifierValuesFromIdentity = BdcUtility.GetIdentifierValuesFromIdentity(text2);
						if (identifierValuesFromIdentity != null && identifierValuesFromIdentity.Length > 0)
						{
							identifierValues = identifierValuesFromIdentity;
						}
					}
				}
			}
			return identifierValues;
		}
	}

	public IEntity SelectedConsumerEntity => entity;

	public BusinessDataItemBuilder()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6083);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		if (!((Control)this).DesignMode && ((WebPart)this).Zone == null)
		{
			return WCUtil.Text((LocStringId)6172);
		}
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((Control)(object)this).RenderControl(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	[LocalizableConnectionProvider("BusinessDataWebPart_SelectedItemConnection_Text", "BDWP Item", typeof(BusinessDataProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IEntityInstanceProvider GetProvider()
	{
		return this;
	}

	public void SetConsumerSystemInstance(ILobSystemInstance lobSystemInstance)
	{
		this.lobSystemInstance = lobSystemInstance;
	}

	public void SetConsumerEntities(IList<IEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		if (entities.Count > 1)
		{
			throw new ArgumentException("More than one entity passed to EntityInstanceBuilder.SetConsumerEntities");
		}
		using IEnumerator<IEntity> enumerator = entities.GetEnumerator();
		if (enumerator.MoveNext())
		{
			IEntity current = enumerator.Current;
			entity = current;
		}
	}

	public IEntityInstance GetEntityInstance(IView desiredView)
	{
		if (desiredView != null && !string.Equals(desiredView.Name, entity.GetDefaultSpecificFinderView().Name, StringComparison.Ordinal))
		{
			throw new NotSupportedException();
		}
		if (entityInstance == null)
		{
			entityInstance = BdcUtility.FindEntity(entity, entity.GetDefaultSpecificFinderView().Name, IdentifierValues, lobSystemInstance);
		}
		return entityInstance;
	}

	public string GetEntityInstanceId()
	{
		return EntityInstanceIdEncoder.EncodeEntityInstanceId(IdentifierValues);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		string text = SPHttpUtility.HtmlEncode(GetEntityNameMessage());
		SetLiteralText("BDC_Profile_PageTitleLabel", text);
		SetLiteralText("BDC_Profile_SiteNameLabel", text);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		messagePanel = new MessagePanel();
		((Control)(object)this).Controls.Add(messagePanel);
		if (((Control)this).DesignMode)
		{
			((WebPart)(object)this).Hidden = false;
		}
		else
		{
			WebPartManager webPartManager = ((WebPart)this).WebPartManager;
			if (webPartManager == null)
			{
				webPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
			}
			if (webPartManager != null && webPartManager.DisplayMode.AllowPageDesign)
			{
				((WebPart)(object)this).Hidden = false;
			}
			else
			{
				((WebPart)(object)this).Hidden = true;
			}
		}
		if (!((WebPart)(object)this).Hidden)
		{
			if (HasTimeBombExpired)
			{
				messagePanel.AddMessage(MessageKind.Error, (LocStringId)7101);
			}
			else
			{
				messagePanel.AddMessage(MessageKind.Informative, (LocStringId)6084);
			}
		}
		((Control)this).CreateChildControls();
	}

	internal string GetEntityNameMessage()
	{
		//IL_0149: Expected O, but got Unknown
		//IL_0186: Expected O, but got Unknown
		//IL_01d4: Expected O, but got Unknown
		string result;
		try
		{
			if (entity == null)
			{
				result = StringResourceManager.GetString((LocStringId)6289);
			}
			else
			{
				try
				{
					INamedPropertyDictionary properties = ((IMetadataObject)entity).GetProperties();
					IEntityInstance val;
					if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Title") && (val = GetEntityInstance(null)) != null)
					{
						string text = ((IReadOnlyDictionary<string, object>)(object)properties)["Title"] as string;
						if (text == null)
						{
							ULS.SendTraceTag(947482998u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Expected the CanonicalName property of entity '" + ((IMetadataStruct)entity).Name + "' in LOB system '" + ((IMetadataStruct)lobSystemInstance).Name + "' to be a string, but it was not.");
							text = ((IReadOnlyDictionary<string, object>)(object)properties)["Title"].ToString();
						}
						result = Convert.ToString(val.GetFormatted(text), CultureInfo.InvariantCulture);
					}
					else if (((IMetadataObject)entity).ContainsLocalizedDisplayName())
					{
						result = ((IMetadataObject)entity).GetLocalizedDisplayName();
					}
					else
					{
						result = ((IMetadataObject)entity).GetDefaultDisplayName();
						ILobSystem lobSystem = ((IDataClass)entity).GetLobSystem();
						ULS.SendTraceTag(947482999u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The CanonicalNamePropertyName property has not been defined for Application {0}, Entity {1}. Using the DefaultDisplayName as the title of the profile page.", ((IMetadataObject)lobSystem).GetDefaultDisplayName(), ((IMetadataObject)entity).GetDefaultDisplayName());
					}
				}
				catch (MetadataException ex)
				{
					MetadataException e = ex;
					LogNameRetrievalError(entity, (Exception)(object)e);
					result = ((IMetadataStruct)entity).Name;
				}
				catch (ArgumentException e2)
				{
					LogNameRetrievalError(entity, e2);
					result = ((IMetadataStruct)entity).Name;
				}
				catch (AccessDeniedException ex2)
				{
					AccessDeniedException e3 = ex2;
					LogError((Exception)(object)e3, serious: true);
					result = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6257), new object[2]
					{
						BdcUtility.GetLocalizedName((IMetadataObject)(object)entity),
						BdcUtility.GetLocalizedName((IMetadataObject)(object)GetSystemInstance(entity))
					});
				}
				catch (AuthenticationException ex3)
				{
					AuthenticationException ex4 = ex3;
					LogError((Exception)(object)ex4, serious: true);
					result = BdcUtility.GetAccessDeniedErrorString(ex4, displayCredentialsLink: false);
				}
			}
		}
		catch (Exception e4)
		{
			LogError(e4, serious: true);
			result = StringResourceManager.GetString((LocStringId)6161);
		}
		return result;
	}

	private void SetLiteralText(string controlID, string text)
	{
		if (WCUtil.FindControl(((Control)(object)this).Page.Controls, controlID) is Literal literal)
		{
			literal.Text = SPHttpUtility.NoEncode(text);
		}
	}

	private static ILobSystemInstance GetSystemInstance(IEntity entity)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ILobSystemInstance val = null;
		using (IEnumerator<ILobSystemInstance> enumerator = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances()).Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ILobSystemInstance current = enumerator.Current;
				val = current;
			}
		}
		if (val == null)
		{
			throw new MetadataException("No system instance found for entity " + ((IMetadataStruct)entity).Id.ToString(CultureInfo.InvariantCulture));
		}
		return val;
	}

	private static void LogError(Exception e, bool serious)
	{
		if (serious)
		{
			ULS.SendExceptionTag(930115428u, ULSCat.msoulscat_SPS_BusinessData, e);
		}
		else
		{
			ULS.SendTraceTag(947483000u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "An exception occurred: " + e.ToString());
		}
	}

	private static void LogNameRetrievalError(IEntity entity, Exception e)
	{
		ILobSystem lobSystem = ((IDataClass)entity).GetLobSystem();
		ULS.SendTraceTag(947483001u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error retrieving CanonicalNamePropertyName property for Application {0}, Entity {1}. Using the .Name property as the title of the profile page.", ((IMetadataObject)lobSystem).GetDefaultDisplayName(), ((IMetadataObject)entity).GetDefaultDisplayName());
		LogError(e, serious: false);
	}
}
