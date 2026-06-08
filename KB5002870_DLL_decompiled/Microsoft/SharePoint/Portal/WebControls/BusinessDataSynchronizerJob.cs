using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("This method is obsolete.")]
internal class BusinessDataSynchronizerJob : LongRunningOperationJob
{
	internal string SrpName;

	internal SPWeb Web;

	internal Guid WebId = Guid.Empty;

	internal Guid ListId = Guid.Empty;

	internal string ColumnName;

	internal string ColumnTitle;

	private int failureCount;

	private int successCount;

	public override void DoWork()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		string text = null;
		LobSystemInstance lobSystemInstance = null;
		Entity entity = null;
		checked
		{
			try
			{
				val = new SPSite(base.SiteId);
				val2 = val.OpenWeb(WebId);
				SPList list = val2.Lists.GetList(ListId, true);
				base.JobTitle = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6268), new object[1] { ColumnTitle }));
				base.TotalOperationsToBePerformed = list.ItemCount - ((SPBaseCollection)list.Folders).Count;
				base.OperationsPerformed = 0;
				base.StatusDescription = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6271), new object[2]
				{
					base.OperationsPerformed + 1,
					base.TotalOperationsToBePerformed
				});
				UpdateStatus();
				SqlSessionProvider.Instance().SetSharedResourceProviderToUse(SrpName);
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(ColumnName);
				if (!(fieldByInternalName is BusinessDataField))
				{
					throw new BusinessDataListConfigurationException("The field " + ColumnName + " is not a business data field");
				}
				BusinessDataField businessDataField = (BusinessDataField)(object)fieldByInternalName;
				base.OperationsPerformed = 0;
				businessDataField.GetSecondaryFieldsNames();
				string property = ((SPField)businessDataField).GetProperty("SecondaryFieldWssNames");
				if (!string.IsNullOrEmpty(property))
				{
					property.Split(':');
				}
				lobSystemInstance = ApplicationRegistry.GetLobSystemInstanceByName(businessDataField.SystemInstanceName);
				entity = lobSystemInstance.GetEntities()[businessDataField.EntityName];
				entity.GetSpecificFinderView();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(925989425u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while synchronizing business data " + ex.ToString());
				text = BdcClientUtil.ConstructErrorMessage(ex, lobSystemInstance, entity, execution: true, javaScriptSsoUrl: false);
			}
			finally
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (text == null)
				{
					stringBuilder.Append(StringResourceManager.GetString((LocStringId)6266));
				}
				stringBuilder.Append("<br>");
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6267), new object[1] { successCount }));
				if (failureCount > 0)
				{
					stringBuilder.Append("<br>");
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6269), new object[2]
					{
						failureCount,
						SPEncode.HtmlEncode(lobSystemInstance.Name)
					}));
				}
				if (text != null)
				{
					stringBuilder.Append("<br>");
					stringBuilder.Append(text);
				}
				base.StatusDescription = stringBuilder.ToString();
				if (val != null)
				{
					val.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
				Dispose();
			}
		}
	}

	private void UpdateListItem(SPListItem item, BusinessDataField bizDataField, LobSystemInstance sysinst, Entity entity, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View view, string[] secondaryBdcFieldNames, string[] secondaryWssFieldNames)
	{
		string bdcFieldName = bizDataField.BdcFieldName;
		string text = null;
		checked
		{
			try
			{
				text = (string)((SPItem)item)[((SPField)bizDataField).RelatedField];
				if (text == null)
				{
					base.OperationsPerformed++;
					return;
				}
				object[] subIdentifierValues = EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
				IEntityInstance entityInstance = entity.FindSpecific(subIdentifierValues, sysinst);
				IList<object> identifierValues = entityInstance.GetIdentifierValues();
				object[] array = new object[identifierValues.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = identifierValues[i];
				}
				((SPItem)item)[((SPField)bizDataField).RelatedField] = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
				foreach (Field field in view.Fields)
				{
					string name = field.Name;
					if (name == bdcFieldName)
					{
						((SPItem)item)[((SPField)bizDataField).InternalName] = Convert.ToString(entityInstance.GetFormatted(field), CultureInfo.InvariantCulture);
					}
					for (int j = 0; j < secondaryBdcFieldNames.Length; j++)
					{
						if (name == secondaryBdcFieldNames[j])
						{
							((SPItem)item)[secondaryWssFieldNames[j]] = Convert.ToString(entityInstance.GetFormatted(field), CultureInfo.InvariantCulture);
						}
					}
				}
			}
			catch (ObjectNotFoundException ex)
			{
				ULS.SendTraceTag(925989426u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Object not found while synchronizing business data item with ID {0}, exception {1}", new object[2]
				{
					text,
					ex.ToString()
				}));
				failureCount++;
			}
			((SPItem)item).Update();
			successCount++;
			base.OperationsPerformed++;
		}
	}
}
