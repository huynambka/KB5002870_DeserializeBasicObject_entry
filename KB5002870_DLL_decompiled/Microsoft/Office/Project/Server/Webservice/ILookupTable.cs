using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("LookupTable")]
public interface ILookupTable
{
	[PSIWebMethod("Checks out specified lookup tables", "ManageEnterpriseCustomFields")]
	void CheckOutLookupTables(Guid[] array);

	[PSIWebMethod("Checks in specified lookup tables", "CustomPermissions")]
	void CheckInLookupTables(Guid[] array, bool force);

	[PSIWebMethod("Returns Lookup Table and the corresponding Code Mask.", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageEnterpriseCustomFields", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	LookupTableMultiLangDataSet ReadLookupTablesMultiLang(string xmlFilter, bool autoCheckOut);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows Creation of LookupTables and their corresponding Code Masks", "ManageEnterpriseCustomFields")]
	void CreateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Allows Deletion of Entire Lookup Tables. ", "ManageEnterpriseCustomFields")]
	void DeleteLookupTables(Guid[] ltGuids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows Creation, Updating and Deletion of LookupTables and their corresponding Code Masks", "ManageEnterpriseCustomFields")]
	void UpdateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Returns Lookup Table and the corresponding Code Mask.  The language parameter is only used in absense of xmlFilter.", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageEnterpriseCustomFields", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	LookupTableDataSet ReadLookupTables(string xmlFilter, bool autoCheckOut, int language);

	[PSIWebMethod("Returns Lookup Table and the corresponding Code Mask of specified lookuptables.", "LogOn", IsReadOnlySafeMethod = true)]
	LookupTableDataSet ReadLookupTablesByUids(Guid[] ltUidList, bool autoCheckOut, int language);

	[PSIWebMethod("Returns Lookup Table and the corresponding Code Mask of specified lookuptables.", "LogOn", IsReadOnlySafeMethod = true)]
	LookupTableMultiLangDataSet ReadLookupTablesMultiLangByUids(Guid[] ltUidList, bool autoCheckOut);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows Creation of LookupTables and their corresponding Code Masks.", "ManageEnterpriseCustomFields")]
	void CreateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows Creation, Updating and Deletion of LookupTables and their corresponding Code Masks.", "ManageEnterpriseCustomFields")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);
}
