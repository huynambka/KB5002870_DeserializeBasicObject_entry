using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Comment : ICloneable
{
	private const long defaultID = -1L;

	public static long DefaultID => -1L;

	public DateTime CreationDate { get; set; }

	public DateTime ModifiedDate { get; set; }

	public long CommentID { get; set; }

	public long AuthorID { get; set; }

	public long PageID { get; set; }

	public long ShapeID { get; set; }

	public string CommentPlainText { get; set; }

	public bool Completed { get; set; }

	public static Comment Create()
	{
		return new Comment();
	}

	public static bool InvalidShapeID(long shapeID)
	{
		if (shapeID != -1)
		{
			return shapeID < 0;
		}
		return false;
	}

	public static bool InvalidPageID(long pageID)
	{
		return pageID < 0;
	}

	public static bool InvalidAuthorID(long authorID)
	{
		return authorID < 0;
	}

	private Comment()
	{
		CreationDate = DateTime.UtcNow;
		ModifiedDate = CreationDate;
		CommentID = -1L;
		AuthorID = -1L;
		PageID = -1L;
		ShapeID = DefaultID;
		CommentPlainText = string.Empty;
		Completed = false;
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
