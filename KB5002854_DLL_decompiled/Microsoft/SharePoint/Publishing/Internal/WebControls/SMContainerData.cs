using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMContainerData : DataAdapter
{
	private SPWeb parentWeb;

	private SPWeb cultureWeb;

	private SMDataSource siteMgmtDataSource;

	private bool userootweb;

	private bool UseRootWebCulture
	{
		get
		{
			return userootweb;
		}
		set
		{
			userootweb = value;
		}
	}

	private SMContainerData()
	{
		UseRootWebCulture = false;
	}

	public SMContainerData(SMDataSource siteManagerDataSource)
	{
		siteMgmtDataSource = siteManagerDataSource;
		UseRootWebCulture = true;
	}

	public override int Fill(DataSet dataSet)
	{
		int num = 0;
		if (dataSet == null)
		{
			return num;
		}
		ObjectSerializer objectSerializer = null;
		checked
		{
			try
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(siteMgmtDataSource.SiteMgmtContext);
				parentWeb = objectSerializer.Web;
				cultureWeb = parentWeb;
				if (UseRootWebCulture)
				{
					cultureWeb = SPControl.GetContextWeb(HttpContext.Current);
				}
				if (dataSet.Tables[siteMgmtDataSource.SiteMgmtContext] == null)
				{
					DataTable table = CreateTable(dataSet);
					num += LoadChildWebs(table);
					if (siteMgmtDataSource.ShowWebFolders)
					{
						num += LoadChildFolders(table);
					}
					if (siteMgmtDataSource.ShowWebLists)
					{
						num += LoadChildLists(table);
					}
					num += LoadChildFiles(table);
				}
			}
			finally
			{
				objectSerializer.Release();
			}
			return num;
		}
	}

	private DataTable CreateTable(DataSet dataSet)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = dataSet.Tables[siteMgmtDataSource.SiteMgmtContext];
		if (dataTable != null)
		{
			return dataTable;
		}
		if (siteMgmtDataSource.ColumnDefinitions == null)
		{
			ULS.SendTraceTag(947155767u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.CreateTable: Datasource Columndefinitions were null for context {0}", siteMgmtDataSource.SiteMgmtContext);
			throw new InvalidDataException(Resources.GetFormattedString("SmtnullDataError", "SMContainerData.CreateTable", siteMgmtDataSource.SiteMgmtContext));
		}
		dataTable = new DataTable(siteMgmtDataSource.SiteMgmtContext);
		dataTable.Locale = cultureWeb.Locale;
		foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
		{
			string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
			SPFieldType columnType = siteMgmtDataSource.ColumnDefinitions.GetColumnType(columnName);
			Type dataType = SMDataSource.MapSPFieldTypeToSystemType(columnType);
			DataColumn column = new DataColumn(internalName, dataType);
			dataTable.Columns.Add(column);
		}
		dataSet.Tables.Add(dataTable);
		return dataTable;
	}

	private int LoadChildWebs(DataTable table)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		int num = 0;
		if (parentWeb == null)
		{
			return num;
		}
		SPWebCollection subwebsForCurrentUser = parentWeb.GetSubwebsForCurrentUser();
		ObjectSerializer objectSerializer = null;
		foreach (SPWeb item in (SPBaseCollection)subwebsForCurrentUser)
		{
			SPWeb val = item;
			if (val.IsAppWeb)
			{
				continue;
			}
			DataRow dataRow = table.NewRow();
			try
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(val);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(947482164u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.LoadChildWebs: Getting objectserializer hit unauthorized access for subweb:'{0}' ", val.ServerRelativeUrl);
				continue;
			}
			foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
			{
				string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
				if (internalName.Equals("EncodedID"))
				{
					dataRow[internalName] = objectSerializer.Id;
				}
				else if (internalName.Equals("TypeImage"))
				{
					dataRow[internalName] = objectSerializer.Id;
				}
				else if (internalName.Equals("TypeId"))
				{
					dataRow[internalName] = objectSerializer.Type;
				}
				else if (internalName.Equals("Title"))
				{
					dataRow[internalName] = val.Title;
				}
				else if (internalName.Equals("LastModified"))
				{
					string value = SPUtility.FormatDate(cultureWeb, val.LastItemModifiedDate, (SPDateFormat)1);
					dataRow[internalName] = value;
				}
				else
				{
					dataRow[internalName] = DBNull.Value;
				}
			}
			table.Rows.Add(dataRow);
			num = checked(num + 1);
		}
		return num;
	}

	private int LoadChildFolders(DataTable table)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		int num = 0;
		if (parentWeb == null)
		{
			return num;
		}
		SPFolderCollection folders = parentWeb.Folders;
		ObjectSerializer objectSerializer = null;
		try
		{
			foreach (SPFolder item in (SPBaseCollection)folders)
			{
				SPFolder val = item;
				DataRow dataRow = table.NewRow();
				objectSerializer = ObjectSerializer.GetObjectSerializer(val);
				foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
				{
					string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
					if (internalName.Equals("EncodedID"))
					{
						dataRow[internalName] = objectSerializer.Id;
					}
					else if (internalName.Equals("TypeImage"))
					{
						dataRow[internalName] = objectSerializer.Id;
					}
					else if (internalName.Equals("TypeId"))
					{
						dataRow[internalName] = objectSerializer.Type;
					}
					else if (internalName.Equals("Title"))
					{
						dataRow[internalName] = val.Name;
					}
					else
					{
						dataRow[internalName] = DBNull.Value;
					}
				}
				table.Rows.Add(dataRow);
				num = checked(num + 1);
				objectSerializer.Release();
			}
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(947482165u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.LoadChildFolders: Unauthorized access getting folders for parent web:'{0}' ", parentWeb.ServerRelativeUrl);
		}
		return num;
	}

	private int LoadChildFiles(DataTable table)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		int num = 0;
		if (parentWeb == null)
		{
			return num;
		}
		SPFileCollection files = parentWeb.Files;
		ObjectSerializer objectSerializer = null;
		try
		{
			foreach (SPFile item in (SPBaseCollection)files)
			{
				SPFile val = item;
				DataRow dataRow = table.NewRow();
				objectSerializer = ObjectSerializer.GetObjectSerializer(val);
				foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
				{
					string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
					if (internalName.Equals("EncodedID"))
					{
						dataRow[internalName] = objectSerializer.Id;
					}
					else if (internalName.Equals("TypeImage"))
					{
						dataRow[internalName] = objectSerializer.Id;
					}
					else if (internalName.Equals("TypeId"))
					{
						dataRow[internalName] = objectSerializer.Type;
					}
					else if (internalName.Equals("Title"))
					{
						string text = val.Name;
						if (text.LastIndexOf(".", StringComparison.Ordinal) > 0)
						{
							text = text.Substring(0, text.LastIndexOf(".", StringComparison.Ordinal));
						}
						if (objectSerializer.IsDefaultPage)
						{
							text += Resources.GetString("SmtMarkAsDefault");
						}
						dataRow[internalName] = text;
					}
					else if (internalName.Equals("LastModified"))
					{
						string value = SPUtility.FormatDate(cultureWeb, val.TimeLastModified, (SPDateFormat)1);
						dataRow[internalName] = value;
					}
					else
					{
						dataRow[internalName] = DBNull.Value;
					}
				}
				table.Rows.Add(dataRow);
				num = checked(num + 1);
				objectSerializer.Release();
			}
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(947482166u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.LoadChildFiles: Unauthorized access getting files for parent web:'{0}' ", parentWeb.ServerRelativeUrl);
		}
		return num;
	}

	private int LoadChildLists(DataTable table)
	{
		//IL_001d: Expected O, but got Unknown
		//IL_01c1: Expected O, but got Unknown
		int num = 0;
		if (parentWeb == null)
		{
			return num;
		}
		SPListCollection val = null;
		try
		{
			val = parentWeb.Lists;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(947467108u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.LoadChildLists -  '{0}' encountered exception:\n'{1}'", parentWeb.ServerRelativeUrl, ((Exception)(object)ex2).Message);
			return num;
		}
		ObjectSerializer objectSerializer = null;
		bool listsForCurrentUser = val.ListsForCurrentUser;
		val.ListsForCurrentUser = true;
		checked
		{
			for (int i = 0; i < ((SPBaseCollection)val).Count; i++)
			{
				DataRow dataRow = table.NewRow();
				try
				{
					SPList val2 = val[i];
					if (val2.Hidden && !siteMgmtDataSource.ShowHiddenLists)
					{
						continue;
					}
					objectSerializer = ObjectSerializer.GetObjectSerializer(val2);
					foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
					{
						string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
						if (internalName.Equals("EncodedID"))
						{
							dataRow[internalName] = objectSerializer.Id;
						}
						else if (internalName.Equals("TypeImage"))
						{
							dataRow[internalName] = objectSerializer.Id;
						}
						else if (internalName.Equals("TypeId"))
						{
							dataRow[internalName] = objectSerializer.Type;
						}
						else if (internalName.Equals("Title"))
						{
							dataRow[internalName] = val2.Title;
						}
						else if (internalName.Equals("LastModified"))
						{
							string value = SPUtility.FormatDate(cultureWeb, val2.LastItemModifiedDate, (SPDateFormat)1);
							dataRow[internalName] = value;
						}
						else
						{
							dataRow[internalName] = DBNull.Value;
						}
					}
					goto IL_0212;
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(947467109u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerData.LoadChildLists -  '{0}' encountered exception on list #{1}:\n'{2}'", parentWeb.ServerRelativeUrl, Convert.ToString(num, CultureInfo.InvariantCulture), ((Exception)(object)ex4).Message);
					dataRow.Delete();
				}
				continue;
				IL_0212:
				table.Rows.Add(dataRow);
				num++;
				objectSerializer.Release();
			}
			val.ListsForCurrentUser = listsForCurrentUser;
			return num;
		}
	}
}
