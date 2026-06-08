using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017ED RID: 6125
	internal class RoleAssignmentsImport : SqlBatchImport
	{
		// Token: 0x0600FD60 RID: 64864 RVA: 0x0063BB4C File Offset: 0x00639D4C
		public RoleAssignmentsImport(ImportStreamingContext context, SPSite site, SPWeb web, string parentWebUrl, XmlReader xr, int iBatchSize)
			: base(context, site, web, xr, true, iBatchSize, "RoleAssignments", "RoleAssignment")
		{
			this.m_parentWebUrl = parentWebUrl;
		}

		// Token: 0x0600FD61 RID: 64865 RVA: 0x0063BB79 File Offset: 0x00639D79
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return base.ShouldRun(settings, context) && SecurityCheck.OnRoleImport(context, base.Web);
		}

		// Token: 0x0600FD62 RID: 64866 RVA: 0x0063BB94 File Offset: 0x00639D94
		public override void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			Guid guid = Guid.Empty;
			Guid empty = Guid.Empty;
			string text = "Assignment";
			bool flag = context.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
			ReadAttribute.Guid(xr, "ObjectId", out guid, true, Guid.Empty, "ImportRoleAssignmentsError");
			string text2;
			ReadAttribute.String(xr, "ObjectUrl", out text2, true, null, "ImportRoleAssignmentsError");
			int num;
			ReadAttribute.Int32(xr, "ObjectType", out num, true, 0, "ImportRoleAssignmentsError");
			ulong num2;
			ReadAttribute.Ulong(xr, "AnonymousPermMask", out num2, true, 0UL, "ImportRoleAssignmentsError");
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				string.IsNullOrEmpty(text2) ? "/" : text2
			}));
			guid = SecurityObjectSerializer.ResolveScopeObject(context, session, guid, base.Web, (SPObjectType)num, text2, this.m_parentWebUrl);
			bool flag2 = !guid.Equals(Guid.Empty);
			bool flag3 = false;
			if (flag2)
			{
				string text3 = ((num == 2) ? null : guid.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				try
				{
					int num3;
					base.Web.Request.ResetSecurityScope(base.Web.Url, (uint)num, text3, (num == 2) ? guid : Guid.Empty, true, false, false, out empty, out num3, false, false);
					string serverRelativeUrl = base.Web.ServerRelativeUrl;
					SPSite site = base.Web.Site;
					try
					{
						base.Web.Close();
					}
					catch (NullReferenceException)
					{
					}
					base.Web = site.OpenWeb(serverRelativeUrl);
					context.ObjectManager.SetCurrentWeb(base.Web);
					if (num == 0 || num == 1)
					{
						base.Web.Request.SetAnonymousAccessMask(base.Web.Url, (num == 0) ? null : text3, num2);
					}
				}
				catch
				{
					flag3 = true;
				}
			}
			if (!flag2 || flag3)
			{
				context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", new object[] { string.IsNullOrEmpty(text2) ? "/" : text2 }));
			}
			if (!xr.IsEmptyElement)
			{
				for (;;)
				{
					int[] array = new int[1];
					xr.Read();
					if (xr.Name != text)
					{
						break;
					}
					if (flag2)
					{
						bool flag4 = false;
						int num4;
						ReadAttribute.Int32(xr, "RoleId", out num4, true, 0, "ImportRoleAssignmentsError");
						int num5;
						ReadAttribute.Int32(xr, "PrincipalId", out num5, true, 0, "ImportRoleAssignmentsError");
						int num6 = num4;
						if (context.ObjectManager.GetMappedRole(base.Web, num4, out num6))
						{
							array[0] = context.ObjectManager.ConvertToDestUserId(num5, false, ref flag4);
							if (array[0] != -1 && (!flag || flag4))
							{
								object obj = array;
								object obj2 = null;
								base.Web.Request.UpdateMembers(base.Web.Url, (uint)num, (num == 1) ? guid.ToString("B").ToUpper(CultureInfo.InvariantCulture) : text2, ref empty, num6, -1, ref obj2, ref obj, ref obj2, ref obj2, false, false);
							}
						}
					}
				}
				return;
			}
		}

		// Token: 0x04009C33 RID: 39987
		private string m_parentWebUrl;
	}
}
