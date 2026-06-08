using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

internal class TbhCase : BaseCase
{
	private const string NotSupportedMessage = "Function not supported in Time-Based Hold Policy";

	internal override bool CaseClosed => false;

	internal override DateTime ClosedDate
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override DateTime? CloseDate
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override string BlockDeleteMessage => SPUtility.GetLocalizedString("$Resources:dlccore,TbhBlockCaseDelete;", (string)null, base.Parent.CaseWeb.Language);

	internal override SPContentTypeId SourceGroupContentTypeId => DlcContentTypeIds.ComplianceSourceGroup;

	internal override SPContentTypeId LocationContentTypeId => DlcContentTypeIds.ComplianceLocation;

	internal override SavedSearchCollection SavedSearches
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override ExportCollection Exports
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override SPList ExportsList
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override SPList SavedSearchesList
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override IDictionary<int, SavedSearch> SavedSearchesDictionary
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override CustodianCollection Custodians
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal override SPList CustodianList
	{
		get
		{
			throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
		}
	}

	internal TbhCase(SPWeb web, Case parent)
		: base(web, parent)
	{
		SPFeature val = web.Site.Features[DlcFeatureIds.TimeBasedHoldConsole];
		if (val == null)
		{
			throw new ArgumentException("feature");
		}
	}

	internal override void CloseCase()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override void CloseCase(DateTime closeDate)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override void OpenCase()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override Export CreateExport()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override Export CreateExport(bool includeVersions, bool rightsManagement, bool exportStructure)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override Source CreateMailbox()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override IList<int> CreateMailboxesFromSourceValidation(SourceValidation validator, bool createCustodians, bool expandGroupMembership)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override SavedSearch CreateSavedSearch()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override string GetExportContent(List<int> sourceIds)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override bool TryGetSavedSearchById(int id, out SavedSearch savedSearch)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	internal override bool NameExists(string name)
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}

	public override Custodian CreateCustodian()
	{
		throw new NotSupportedException("Function not supported in Time-Based Hold Policy");
	}
}
