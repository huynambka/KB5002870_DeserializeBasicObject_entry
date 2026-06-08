using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
internal class ResultBlockData : IUpdateChecker
{
	[DataMember]
	public Guid Id { get; set; }

	[DataMember]
	public MultiLingualString<ResultBlockData> Title { get; set; }

	[DataMember]
	public bool PromotedBlock { get; set; }

	[DataMember]
	public QueryTransform QueryTransform { get; set; }

	[DataMember]
	public bool ShowMoreLink { get; set; }

	[DataMember]
	public string MoreLinkUrl { get; set; }

	[DataMember]
	public string GroupTemplateUrl { get; set; }

	[DataMember]
	public string ItemTemplateUrl { get; set; }

	[DataMember]
	public string ResultTableType { get; set; }

	[DataMember]
	private string SerializedQueryBuilderState { get; set; }

	public QueryBuilderState QueryBuilderState { get; set; }

	public bool IsReadOnly => false;

	public ResultBlockData()
	{
	}

	public ResultBlockData(CreateResultBlockAction resultBlockAction)
	{
		Id = resultBlockAction.Id;
		MultiLingualString<ResultBlockData> multiLingualString = new MultiLingualString<ResultBlockData>(0, resultBlockAction.Parent.DefaultLanguageLCID, this);
		resultBlockAction.ResultTitle.CopyTo(multiLingualString);
		Title = multiLingualString;
		PromotedBlock = resultBlockAction.AlwaysShow;
		QueryTransform = resultBlockAction.QueryTransform;
		ShowMoreLink = !string.IsNullOrEmpty(resultBlockAction.ResultTitleUrl);
		MoreLinkUrl = resultBlockAction.ResultTitleUrl;
		GroupTemplateUrl = resultBlockAction.GroupTemplateId ?? string.Empty;
		ItemTemplateUrl = resultBlockAction.ItemTemplateId ?? string.Empty;
		ResultTableType = resultBlockAction.ResultTableType;
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
		SerializedQueryBuilderState = QueryRulesUtilities.SerializeQueryBuilderState(QueryBuilderState);
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		QueryBuilderState = QueryRulesUtilities.DeserializeQueryBuilderState(SerializedQueryBuilderState);
	}

	public void CopyDataFrom(ResultBlockData source)
	{
		Id = source.Id;
		Title = source.Title.Copy();
		PromotedBlock = source.PromotedBlock;
		QueryTransform = source.QueryTransform;
		ShowMoreLink = source.ShowMoreLink;
		MoreLinkUrl = source.MoreLinkUrl;
		GroupTemplateUrl = source.GroupTemplateUrl;
		ItemTemplateUrl = source.ItemTemplateUrl;
		QueryBuilderState = source.QueryBuilderState;
		ResultTableType = source.ResultTableType;
	}

	public void CopyDataTo(CreateResultBlockAction resultBlockAction)
	{
		Title.CopyTo(resultBlockAction.ResultTitle);
		resultBlockAction.AlwaysShow = PromotedBlock;
		resultBlockAction.QueryTransform = new QueryTransform(QueryTransform, resultBlockAction);
		if (ShowMoreLink)
		{
			resultBlockAction.ResultTitleUrl = MoreLinkUrl;
		}
		else
		{
			resultBlockAction.ResultTitleUrl = string.Empty;
		}
		resultBlockAction.GroupTemplateId = GroupTemplateUrl;
		resultBlockAction.ItemTemplateId = ItemTemplateUrl;
		resultBlockAction.ResultTableType = ResultTableType;
	}

	public void OnPreChange(string objectName)
	{
	}

	public void OnAfterChange()
	{
	}
}
