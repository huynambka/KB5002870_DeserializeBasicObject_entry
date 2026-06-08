using System;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal sealed class CommentsData
{
	internal enum CommitAction
	{
		Add,
		Edit,
		Delete,
		Done,
		Invalid
	}

	private const string XmlCommentsElement = "Comments";

	private const string XmlReadOnlyAttribute = "ReadOnly";

	private const string XmlCommentEntryElement = "CommentEntry";

	private const string XmlAttributeCommentID = "CommentID";

	private const string XmlAttributePageID = "PageID";

	private const string XmlAttributeShapeID = "ShapeID";

	private const string XmlAttributeAuthor = "Author";

	private const string XmlAttributeResolutionID = "ResolutionID";

	private const string XmlAttributeCreationDate = "CreationDate";

	private const string XmlAttributeModifiedDate = "ModifiedDate";

	private const string XmlAttributeDone = "Done";

	private const string XmlCommentCommitElement = "Comment";

	private const string XmlAttributeAction = "Action";

	private const string CommentAdd = "Add";

	private const string CommentEdit = "Edit";

	private const string CommentDelete = "Delete";

	private const string CommentDone = "Done";

	private XmlAttributeCollection attributes;

	public CommitAction ActionType { get; private set; }

	public string AuthorName => attributes["Author"].Value;

	public string ResolutionID => attributes["ResolutionID"].Value;

	public long CommentID
	{
		get
		{
			if (!long.TryParse(attributes["CommentID"].Value, out var result))
			{
				return -1L;
			}
			return result;
		}
	}

	public long PageID
	{
		get
		{
			if (!long.TryParse(attributes["PageID"].Value, out var result))
			{
				return -1L;
			}
			return result;
		}
	}

	public long ShapeID
	{
		get
		{
			string value = attributes["ShapeID"].Value;
			if (!long.TryParse(value, out var result))
			{
				return -1L;
			}
			return result;
		}
	}

	public DateTime CreationDate => XmlLoadUtility.ParseDateTime(attributes["CreationDate"].Value);

	public DateTime ModifiedDate => XmlLoadUtility.ParseDateTime(attributes["ModifiedDate"].Value);

	public string CommentText { get; private set; }

	public CommentsData(string actionXml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlHelper.SafeLoadXml(actionXml, xmlDocument);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("Comment");
		attributes = xmlNode.Attributes;
		CommentText = xmlNode.InnerText;
		initializeActionType();
	}

	public string updateComments(CommentManager manager)
	{
		string result = string.Empty;
		if (ActionType == CommitAction.Add)
		{
			result = addComment(manager);
		}
		else if (ActionType == CommitAction.Edit)
		{
			Comment comment = manager.FindCommentByID(CommentID);
			if (comment == null || !SameDate(comment.ModifiedDate, ModifiedDate))
			{
				result = addComment(manager);
			}
			else
			{
				comment.CommentPlainText = CommentText;
				comment.ModifiedDate = DateTime.UtcNow;
				result = SerializeCommitResult(ActionType, comment, null);
			}
		}
		else if (ActionType == CommitAction.Delete)
		{
			Comment comment2 = manager.FindCommentByID(CommentID);
			if (SameDate(comment2.ModifiedDate, ModifiedDate))
			{
				manager.RemoveComment(CommentID);
			}
			result = SerializeCommitResult(ActionType, null, null);
		}
		else if (ActionType == CommitAction.Done)
		{
			long commentID = CommentID;
			Comment comment3 = manager.FindCommentByID(commentID);
			comment3.Completed = !comment3.Completed;
			result = SerializeCommitResult(ActionType, comment3, null);
		}
		return result;
	}

	private void initializeActionType()
	{
		switch (attributes["Action"].Value)
		{
		case "Add":
			ActionType = CommitAction.Add;
			break;
		case "Edit":
			ActionType = CommitAction.Edit;
			break;
		case "Delete":
			ActionType = CommitAction.Delete;
			break;
		case "Done":
			ActionType = CommitAction.Done;
			break;
		default:
			ActionType = CommitAction.Invalid;
			break;
		}
	}

	private static bool SameDate(DateTime dt1, DateTime dt2)
	{
		return checked((int)(dt1 - dt2).TotalSeconds) == 0;
	}

	private string addComment(CommentManager manager)
	{
		Author author = Author.Create();
		author.FriendlyName = AuthorName;
		author.ResolutionID = ResolutionID;
		if (!manager.ResolveToExistingAuthor(ref author))
		{
			author.AuthorID = manager.GetNextAuthorID();
			manager.AddAuthor(author);
		}
		Comment comment = Comment.Create();
		comment.AuthorID = author.AuthorID;
		comment.CommentID = manager.GetNextCommentID();
		comment.Completed = false;
		comment.CreationDate = DateTime.UtcNow;
		comment.ModifiedDate = comment.CreationDate;
		comment.PageID = PageID;
		comment.ShapeID = ShapeID;
		comment.CommentPlainText = CommentText;
		manager.AddComment(comment);
		return SerializeCommitResult(CommitAction.Add, comment, author);
	}

	public static string SerializeXmlData(CommentManager manager, long pageID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (manager.HasAnyComments(pageID))
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			XmlWriter writer = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			try
			{
				writer.WriteStartElement("Comments");
				manager.IterateComments(delegate(Comment comment)
				{
					SerializeCommentEntry(manager, comment, writer, pageID);
				});
				writer.WriteEndElement();
				writer.Close();
			}
			finally
			{
				if (writer != null)
				{
					((IDisposable)writer).Dispose();
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static void SerializeCommentEntry(CommentManager manager, Comment comment, XmlWriter writer, long pageID)
	{
		if (comment.PageID == pageID)
		{
			writer.WriteStartElement("CommentEntry");
			Author author = manager.FindAuthorByID(comment.AuthorID);
			string value = ((author == null) ? string.Empty : author.FriendlyName);
			writer.WriteAttributeString("Author", value);
			writer.WriteAttributeString("CommentID", comment.CommentID.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("ShapeID", comment.ShapeID.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("CreationDate", comment.CreationDate.ToString("s", CultureInfo.InvariantCulture));
			writer.WriteAttributeString("ModifiedDate", comment.ModifiedDate.ToString("s", CultureInfo.InvariantCulture));
			writer.WriteAttributeString("Done", comment.Completed ? "true" : "false");
			writer.WriteString(comment.CommentPlainText);
			writer.WriteEndElement();
		}
	}

	public static string SerializeCommitResult(CommitAction actionType, Comment comment, Author author)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
		{
			xmlWriter.WriteStartElement("Comment");
			if (actionType == CommitAction.Add)
			{
				xmlWriter.WriteAttributeString("Action", "Add");
				xmlWriter.WriteAttributeString("CommentID", comment.CommentID.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("Author", author.FriendlyName);
				xmlWriter.WriteAttributeString("ShapeID", comment.ShapeID.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("CreationDate", comment.CreationDate.ToString("s", CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("ModifiedDate", comment.ModifiedDate.ToString("s", CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("Done", comment.Completed ? "true" : "false");
				xmlWriter.WriteString(comment.CommentPlainText);
			}
			switch (actionType)
			{
			case CommitAction.Edit:
				xmlWriter.WriteAttributeString("Action", "Edit");
				xmlWriter.WriteAttributeString("CommentID", comment.CommentID.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("ShapeID", comment.ShapeID.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("CreationDate", comment.CreationDate.ToString("s", CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("ModifiedDate", comment.ModifiedDate.ToString("s", CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("Done", comment.Completed ? "true" : "false");
				xmlWriter.WriteString(comment.CommentPlainText);
				break;
			case CommitAction.Delete:
				xmlWriter.WriteAttributeString("Action", "Delete");
				break;
			case CommitAction.Done:
				xmlWriter.WriteAttributeString("Action", "Done");
				xmlWriter.WriteAttributeString("Done", comment.Completed ? "true" : "false");
				break;
			}
			xmlWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}
}
