using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdCommand : Component, IDbCommand, IDisposable, ICloneable, ICommandContentProvider
{
	private const string timeoutPropName = "Timeout";

	private const string ActivityIDPropertyName = "DbpropMsmdActivityID";

	private CommandType commandType = CommandType.Text;

	private string commandText;

	private Stream commandStream;

	private int timeOut;

	private AdomdConnection connection;

	private AdomdParameterCollection parameters;

	private AdomdPropertyCollection commandProperties;

	private AdomdTransaction transaction;

	private Guid activityID = Guid.Empty;

	[Browsable(false)]
	public Stream CommandStream
	{
		get
		{
			return commandStream;
		}
		set
		{
			if (value != null && !value.CanRead)
			{
				throw new ArgumentException(SR.Command_CommandStreamDoesNotSupportReadingFrom);
			}
			commandStream = value;
		}
	}

	public string CommandText
	{
		get
		{
			return commandText;
		}
		set
		{
			commandText = value;
		}
	}

	public Guid ActivityID
	{
		get
		{
			return activityID;
		}
		set
		{
			activityID = value;
			AddCommandProperty("DbpropMsmdActivityID", activityID);
		}
	}

	public int CommandTimeout
	{
		get
		{
			return timeOut;
		}
		set
		{
			timeOut = value;
			if (timeOut < 0)
			{
				throw new ArgumentException(SR.Command_InvalidTimeout(timeOut.ToString(CultureInfo.CurrentCulture)));
			}
			AddCommandProperty("Timeout", timeOut);
		}
	}

	[Browsable(false)]
	public CommandType CommandType
	{
		get
		{
			return commandType;
		}
		set
		{
			commandType = value;
		}
	}

	public AdomdConnection Connection
	{
		get
		{
			return connection;
		}
		set
		{
			connection = value;
		}
	}

	[Browsable(false)]
	public AdomdParameterCollection Parameters
	{
		get
		{
			if (parameters == null)
			{
				parameters = new AdomdParameterCollection(this);
			}
			return parameters;
		}
	}

	[Browsable(false)]
	public AdomdPropertyCollection Properties
	{
		get
		{
			if (commandProperties == null)
			{
				commandProperties = new AdomdPropertyCollection();
			}
			return commandProperties;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public UpdateRowSource UpdatedRowSource
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	internal IDataReaderConsumer DataReaderConsumer { get; set; }

	IDbConnection IDbCommand.Connection
	{
		get
		{
			return Connection;
		}
		set
		{
			Connection = (AdomdConnection)value;
		}
	}

	IDataParameterCollection IDbCommand.Parameters => Parameters;

	IDbTransaction IDbCommand.Transaction
	{
		get
		{
			return transaction;
		}
		set
		{
			if (value == null)
			{
				transaction = null;
				return;
			}
			if (!(value is AdomdTransaction))
			{
				throw new ArgumentException(SR.Command_OnlyAdomdTransactionObjectIsSupported, "value");
			}
			AdomdTransaction adomdTransaction = value as AdomdTransaction;
			if (adomdTransaction.IsCompleted)
			{
				throw new InvalidOperationException(SR.Command_OnlyActiveTransactionCanBeAssigned);
			}
			if (adomdTransaction.Connection != connection)
			{
				throw new InvalidOperationException(SR.Command_OnlyTransactionAssociatedWithTheSameConnectionCanBeAssigned);
			}
			transaction = adomdTransaction;
		}
	}

	private IDataParameterCollection PrivateParameters => parameters;

	string ICommandContentProvider.CommandText => CommandText;

	Stream ICommandContentProvider.CommandStream => CommandStream;

	bool ICommandContentProvider.IsContentMdx
	{
		get
		{
			if (CommandText != null)
			{
				return IsMdx(CommandText);
			}
			return false;
		}
	}

	public AdomdCommand()
	{
		commandStream = null;
		commandText = null;
		timeOut = 0;
		connection = null;
		parameters = null;
		commandProperties = null;
		transaction = null;
	}

	public AdomdCommand(string commandText)
		: this()
	{
		this.commandText = commandText;
	}

	public AdomdCommand(string commandText, AdomdConnection connection)
		: this(commandText)
	{
		this.connection = connection;
	}

	private AdomdCommand(AdomdCommand originalCommand)
	{
		Connection = originalCommand.Connection;
		CommandText = originalCommand.CommandText;
		CommandStream = originalCommand.CommandStream;
		CommandTimeout = originalCommand.CommandTimeout;
		CommandType = originalCommand.CommandType;
		if (originalCommand.Parameters.Count > 0)
		{
			AdomdParameterCollection adomdParameterCollection = Parameters;
			foreach (AdomdParameter item in (IEnumerable)originalCommand.Parameters)
			{
				adomdParameterCollection.Add(item.Clone());
			}
		}
		if (originalCommand.Properties.Count > 0)
		{
			AdomdPropertyCollection properties = Properties;
			AdomdPropertyCollection.Enumerator enumerator2 = originalCommand.Properties.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				AdomdProperty current = enumerator2.Current;
				properties.Add(new AdomdProperty(current.Name, current.Namespace, current.Value));
			}
		}
	}

	public void Cancel()
	{
		if (connection != null && connection.State == ConnectionState.Open)
		{
			AdomdConnection.CancelCommand(connection);
		}
	}

	public AdomdParameter CreateParameter()
	{
		return new AdomdParameter();
	}

	public int ExecuteNonQuery()
	{
		CheckCanExecute();
		connection.IExecuteProvider.ExecuteAny(this, Properties, PrivateParameters);
		Connection.OpenedReader = null;
		connection.MarkCacheNeedsCheckForValidness();
		return 1;
	}

	public AdomdDataReader ExecuteReader()
	{
		return ExecuteReader(CommandBehavior.Default);
	}

	public AdomdDataReader ExecuteReader(CommandBehavior behavior)
	{
		if ((behavior & CommandBehavior.SingleRow) == CommandBehavior.SingleRow)
		{
			throw new NotSupportedException();
		}
		CheckCanExecute();
		XmlReader xmlReader = connection.IExecuteProvider.ExecuteTabular(behavior, this, Properties, PrivateParameters);
		AdomdDataReader adomdDataReader = AdomdDataReader.CreateInstance(xmlReader, behavior, Connection);
		if (DataReaderConsumer != null)
		{
			DataReaderConsumer.SetDataReader(adomdDataReader);
		}
		Connection.OpenedReader = adomdDataReader;
		return adomdDataReader;
	}

	public object ExecuteScalar()
	{
		throw new NotSupportedException();
	}

	public void Prepare()
	{
		CheckCanExecute();
		connection.IExecuteProvider.Prepare(this, Properties, PrivateParameters);
		Connection.OpenedReader = null;
	}

	public CellSet ExecuteCellSet()
	{
		CheckCanExecute();
		MDDatasetFormatter formatter = connection.IExecuteProvider.ExecuteMultidimensional(this, Properties, PrivateParameters);
		Connection.OpenedReader = null;
		return new CellSet(connection, formatter);
	}

	public object Execute()
	{
		CheckCanExecute();
		XmlaReader xmlaReader = null;
		xmlaReader = connection.IExecuteProvider.Execute(this, Properties, PrivateParameters);
		Connection.OpenedReader = null;
		if (xmlaReader == null)
		{
			connection.MarkCacheNeedsCheckForValidness();
			return null;
		}
		try
		{
			object obj = null;
			if (XmlaClient.IsExecuteResponseS(xmlaReader))
			{
				XmlaClient.StartExecuteResponseS(xmlaReader);
				if (XmlaClient.IsDatasetResponseS(xmlaReader))
				{
					MDDatasetFormatter mDDatasetFormatter = SoapFormatter.ReadDataSetResponse(xmlaReader);
					if (mDDatasetFormatter != null)
					{
						obj = new CellSet(connection, mDDatasetFormatter);
					}
				}
				else if (XmlaClient.IsRowsetResponseS(xmlaReader))
				{
					obj = AdomdDataReader.CreateInstance(xmlaReader, CommandBehavior.Default, connection);
				}
				else if (XmlaClient.IsEmptyResultS(xmlaReader))
				{
					connection.MarkCacheNeedsCheckForValidness();
					XmlaClient.ReadEmptyRootS(xmlaReader);
				}
				else
				{
					if (!XmlaClient.IsMultipleResult(xmlaReader) && !XmlaClient.IsAffectedObjects(xmlaReader))
					{
						connection.MarkCacheNeedsCheckForValidness();
						throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected dataset, rowset, empty or multiple results, got {0}", xmlaReader.Name));
					}
					connection.MarkCacheNeedsCheckForValidness();
					XmlaClient.ReadMultipleResults(xmlaReader);
				}
			}
			if (!(obj is AdomdDataReader))
			{
				xmlaReader.Close();
			}
			else
			{
				Connection.OpenedReader = obj;
			}
			return obj;
		}
		catch (AdomdUnknownResponseException)
		{
			xmlaReader?.Close();
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			xmlaReader?.Close();
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (connection != null)
			{
				connection.Close(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			xmlaReader?.Close();
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (connection != null)
			{
				connection.Close(endSession: false);
			}
			throw;
		}
	}

	public XmlReader ExecuteXmlReader()
	{
		CheckCanExecute();
		XmlaReader xmlaReader = connection.IExecuteProvider.Execute(this, Properties, PrivateParameters);
		Connection.OpenedReader = null;
		if (xmlaReader == null)
		{
			return null;
		}
		try
		{
			XmlaClient.ReadUptoRoot(xmlaReader);
			if (!XmlaClient.IsRowsetResponseS(xmlaReader) && !XmlaClient.IsDatasetResponseS(xmlaReader))
			{
				connection.MarkCacheNeedsCheckForValidness();
			}
			xmlaReader.MaskEndOfStream = true;
			xmlaReader.SkipElements = false;
			Connection.OpenedReader = xmlaReader;
			return xmlaReader;
		}
		catch (AdomdUnknownResponseException)
		{
			xmlaReader?.Close();
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			xmlaReader?.Close();
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (connection != null)
			{
				connection.Close(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			xmlaReader?.Close();
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (connection != null)
			{
				connection.Close(endSession: false);
			}
			throw;
		}
	}

	public AdomdCommand Clone()
	{
		return new AdomdCommand(this);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	IDbDataParameter IDbCommand.CreateParameter()
	{
		return CreateParameter();
	}

	IDataReader IDbCommand.ExecuteReader()
	{
		return ExecuteReader();
	}

	IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
	{
		return ExecuteReader(behavior);
	}

	private void AddCommandProperty(string propKey, object propValue)
	{
		AdomdProperty adomdProperty = new AdomdProperty(propKey, propValue);
		if (commandProperties == null)
		{
			commandProperties = new AdomdPropertyCollection();
		}
		else
		{
			int num = commandProperties.InternalCollection.IndexOf((IXmlaPropertyKey)adomdProperty);
			if (num != -1)
			{
				commandProperties.InternalCollection.RemoveAt(num);
			}
		}
		commandProperties.Add(adomdProperty);
	}

	private void CheckCanExecute()
	{
		if (connection == null)
		{
			throw new InvalidOperationException(SR.Command_ConnectionIsNotSet);
		}
		AdomdUtils.CheckConnectionOpened(connection);
		if (CommandText == null && CommandStream == null)
		{
			throw new InvalidOperationException(SR.Command_CommandTextCommandStreamNotSet);
		}
		if (CommandStream != null && CommandText != null)
		{
			throw new InvalidOperationException(SR.Command_CommandTextCommandStreamBothSet);
		}
	}

	private static bool IsMdx(string statement)
	{
		statement = statement.Trim();
		if (statement.Length != 0)
		{
			return statement[0] != '<';
		}
		return true;
	}
}
