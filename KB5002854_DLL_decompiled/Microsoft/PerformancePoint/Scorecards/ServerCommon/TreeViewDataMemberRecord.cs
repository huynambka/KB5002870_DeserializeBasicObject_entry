using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[DataContract]
public class TreeViewDataMemberRecord
{
	[DataMember(Name = "Tx")]
	private string _caption;

	[DataMember(Name = "Id")]
	public string Id { get; set; }

	[DataMember(Name = "Lv")]
	public int Level { get; set; }

	[DataMember(Name = "Sl")]
	public bool IsSelected { get; set; }

	public static TreeViewDataMemberRecord CreateNew(string id, int level, string caption, bool isSelected)
	{
		TreeViewDataMemberRecord treeViewDataMemberRecord = new TreeViewDataMemberRecord();
		treeViewDataMemberRecord.Id = id;
		treeViewDataMemberRecord.Level = level;
		treeViewDataMemberRecord._caption = caption;
		treeViewDataMemberRecord.IsSelected = isSelected;
		return treeViewDataMemberRecord;
	}
}
