using System;

namespace Microsoft.SharePoint.Comments.Migration;

internal class CommentExportData
{
	internal int Id { get; set; }

	internal int ParentId { get; set; }

	internal byte[] Text { get; set; }

	internal int UserId { get; set; }

	internal DateTime Created { get; set; }

	internal int UIVersion { get; set; }

	internal int? ModifiedBy { get; set; }

	internal DateTime? ModifiedDate { get; set; }

	internal string Location { get; set; }
}
