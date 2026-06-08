using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal class InplaceUpgradeFormTemplates : ServiceUpgradeAction
{
	public override string Description => "Inplace upgrade deploys form templates.";

	public override void FormsServiceUpgrade(FormsService service)
	{
		//IL_00cc: Expected O, but got Unknown
		((SPAction)this).Log.Info("FormsServiceUpgrade() calling inplace upgrade on form templates.");
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)service.FormTemplates)
		{
			try
			{
				if (item.InternallyDeployed)
				{
					((SPAction)this).Log.Info("Calling InPlaceUpgrade() on form template {0} ({1})", new object[2]
					{
						((SPPersistedObject)item).Name,
						((SPPersistedObject)item).Id.ToString()
					});
					item.InPlaceUpgrade();
				}
				else
				{
					((SPAction)this).Log.Info("Running reconversion on form template {0} ({1})", new object[2]
					{
						((SPPersistedObject)item).Name,
						((SPPersistedObject)item).Id.ToString()
					});
					FormTemplateCollection.MarkFormForReconversion(item);
					service.FormTemplates.ReconvertForm(item);
				}
			}
			catch (SPDatabaseException ex)
			{
				SPDatabaseException ex2 = ex;
				string text = string.Format(CultureInfo.InvariantCulture, "SPDatabaseException thrown for InfoPath form.{0} ({1})", new object[2] { item.OriginalFileName, item.FormId });
				((SPAction)this).Log.Warning(text, (Exception)(object)ex2);
				((SPAction)this).Log.Info(((Exception)(object)ex2).StackTrace);
			}
			catch (InfoPathException ex3)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "InfoPathException thrown for InfoPath form.{0} ({1})", new object[2] { item.OriginalFileName, item.FormId });
				((SPAction)this).Log.Warning(text2, (Exception)ex3);
				((SPAction)this).Log.Info(ex3.StackTrace);
			}
		}
		FormsMaintenanceJobDefinition.EnsureOneTimeJob(((SPPersistedObject)service).Farm);
		service.ShowProgressRolesManager = true;
		((SPPersistedObject)service).Update();
	}
}
