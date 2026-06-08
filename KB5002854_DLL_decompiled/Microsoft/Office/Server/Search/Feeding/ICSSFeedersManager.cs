using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Feeding;

[Guid("0FF1CE16-0182-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ICSSFeedersManager
{
	void Init(string addresses, ICompleteDocument onCompletion, int numberOfCSSFeedersPerFlowForRegularCrawl, double numberOfCSSFeedersPerFlowPerCPUForRegularCrawl, int numberOfCSSFeedersPerFlowForContinuousCrawl, double numberOfCSSFeedersPerFlowPerCPUForContinuousCrawl, string debugDocumentIds);

	void EnablePerfCounters(string componentName);

	void EnableResearch(string researchFolder);

	void TurnSkipSubmit();

	void CreateDocument(int docID, string strDocID);

	void SetProperty(int docID, string strDocID, string propertyName, int iVarType, object variantValue);

	void SetBLOB(int docID, string strDocID, string propertyName, byte[] propertyValue);

	void SetGuid(int docID, string strDocID, string propertyName, Guid propertyValue);

	void SubmitDocument(int docID, string strDocID, int operationType, string crawlerFlow, int feedersGroupType);

	void AbandonDocument(int docID, string strDocID);

	void NeedToCreateFeeder(int docID, string strDocID, string crawlerFlow, int feedersGroupType, out int bNeedToCreate);

	void ItemStatus(int docID, out string status);

	void Shutdown();

	void PrepareShutdown();

	void Ping(bool bGCCollect);

	void Abort();
}
