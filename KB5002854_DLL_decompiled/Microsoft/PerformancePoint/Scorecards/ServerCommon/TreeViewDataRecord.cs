using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[DataContract]
public class TreeViewDataRecord
{
	[DataMember(Name = "Members")]
	private IList<TreeViewDataMemberRecord> _members;

	[DataMember(Name = "FirstLevelMembers")]
	private IList<int> _firstLevelMembers;

	[DataMember(Name = "Selections")]
	private IList<int> _selections;

	[DataMember(Name = "OriginalSelections")]
	private IList<int> _originalSelections;

	[DataMember(Name = "TreeId")]
	private string _treeId;

	[DataMember(Name = "WebPartId")]
	private string _webPartId;

	[DataMember(Name = "ParameterLocation")]
	private string _parameterLocation;

	[DataMember(Name = "ExpandFormat")]
	private string _expandFormat;

	[DataMember(Name = "CollapseFormat")]
	private string _collapseFormat;

	[DataMember(Name = "Multi")]
	private bool _isMulti;

	[DataMember(Name = "RTL")]
	private bool _isRTL;

	[DataMember(Name = "Flat")]
	private bool _isFlat;

	[DataMember(Name = "Separator")]
	private string _separator;

	[DataMember(Name = "Ellipsis")]
	private string _ellipsis;

	[DataMember(Name = "MaxExceeded")]
	private string _maxExceeded;

	[DataMember(Name = "MaxExceededToolTip")]
	private string _maxExceededToolTip;

	[DataMember(Name = "MaxNumRenderRecords")]
	private int _maxNumRenderRecords;

	[DataMember(Name = "MaxNumSearchResults")]
	private int _maxNumSearchResults;

	[DataMember(Name = "More")]
	private int _more;

	[DataMember(Name = "MoreTx")]
	private string _moreTx;

	[DataMember(Name = "SearchTx")]
	private string _searchTx;

	[DataMember(Name = "IsSearchEnabled")]
	private bool _isSearchEnabled;

	private TreeViewDataRecord()
	{
	}

	public static TreeViewDataRecord CreateNew(IList<TreeViewDataMemberRecord> members, IList<int> firstLevelMembers, IList<int> selections, IList<int> originalSelections, string treeId, string webPartId, string parameterLocation, string expandFormat, string collapseFormat, bool isMulti, bool isRTL, bool isFlat, string separator, string ellipsis, string maxExceeded, string maxExceededToolTip, int maxNumRenderRecords, int maxNumSearchResults, int more, string moreTx, string searchTx, bool isSearchEnabled)
	{
		TreeViewDataRecord treeViewDataRecord = new TreeViewDataRecord();
		treeViewDataRecord._members = members;
		treeViewDataRecord._firstLevelMembers = firstLevelMembers;
		treeViewDataRecord._selections = selections;
		treeViewDataRecord._originalSelections = originalSelections;
		treeViewDataRecord._treeId = treeId;
		treeViewDataRecord._webPartId = webPartId;
		treeViewDataRecord._parameterLocation = parameterLocation;
		treeViewDataRecord._expandFormat = expandFormat;
		treeViewDataRecord._collapseFormat = collapseFormat;
		treeViewDataRecord._isMulti = isMulti;
		treeViewDataRecord._isRTL = isRTL;
		treeViewDataRecord._isFlat = isFlat;
		treeViewDataRecord._separator = separator;
		treeViewDataRecord._ellipsis = ellipsis;
		treeViewDataRecord._maxExceeded = maxExceeded;
		treeViewDataRecord._maxExceededToolTip = maxExceededToolTip;
		treeViewDataRecord._maxNumRenderRecords = maxNumRenderRecords;
		treeViewDataRecord._maxNumSearchResults = maxNumSearchResults;
		treeViewDataRecord._more = more;
		treeViewDataRecord._moreTx = moreTx;
		treeViewDataRecord._searchTx = searchTx;
		treeViewDataRecord._isSearchEnabled = isSearchEnabled;
		return treeViewDataRecord;
	}
}
