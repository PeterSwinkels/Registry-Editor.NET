'This module's imports and settings.
Option Compare Binary
Option Explicit On
Option Infer Off
Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Convert
Imports System.Drawing
Imports System.Environment
Imports System.Globalization
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.Marshal
Imports System.Text
Imports System.Windows.Forms

'This module contains this program's core procedures.
Public Module CoreModule
   'The Microsoft Windows API constants used by this program:
   Public Const REG_NONE As UInteger = 0UI
   Public Const REG_OPENED_EXISTING_KEY As UInteger = 2UI
   Private Const ERROR_ACCESS_DENIED As UInteger = 5UI
   Private Const ERROR_CALL_NOT_IMPLEMENTED As UInteger = 12UI
   Private Const ERROR_FILE_NOT_FOUND As UInteger = 2UI
   Private Const ERROR_INVALID_HANDLE As UInteger = 6UI
   Private Const ERROR_INVALID_PARAMETER As UInteger = 87UI
   Private Const ERROR_MORE_DATA As UInteger = 234UI
   Private Const ERROR_NO_MORE_ITEMS As UInteger = 259UI
   Private Const ERROR_SUCCESS As UInteger = 0UI
   Private Const FORMAT_MESSAGE_FROM_SYSTEM As UInteger = &H1000UI
   Private Const FORMAT_MESSAGE_IGNORE_INSERTS As UInteger = &H200UI
   Private Const KEY_ALL_ACCESS As UInteger = &HF003FUI
   Private Const KEY_WOW64_64KEY As UInteger = &H100UI
   Private Const REG_BINARY As UInteger = 3UI
   Private Const REG_DWORD As UInteger = 4UI
   Private Const REG_DWORD_BIG_ENDIAN As UInteger = 5UI
   Private Const REG_EXPAND_SZ As UInteger = 2UI
   Private Const REG_LINK As UInteger = 6UI
   Private Const REG_MULTI_SZ As UInteger = 7UI
   Private Const REG_OPTION_NON_VOLATILE As UInteger = 0UI
   Private Const REG_QWORD As UInteger = 11UI
   Private Const REG_SZ As UInteger = 1UI

   <StructLayout(LayoutKind.Sequential)>
   Public Structure FILETIME
      Public dwLowDateTime As UInteger
      Public dwHighDateTime As UInteger
   End Structure

   <StructLayout(LayoutKind.Sequential)>
   Private Structure SECURITY_ATTRIBUTES
      Public nLength As UInteger
      Public lpSecurityDescriptor As IntPtr
      Public bInheritHandle As Boolean
   End Structure

   'The Microsoft Windows API functions used by this program:
   <DllImport("Kernel32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function FormatMessageA(ByVal dwFlags As UInteger,
                                   ByVal lpSource As IntPtr,
                                   ByVal dwMessageId As UInteger,
                                   ByVal dwLanguageId As UInteger,
                                   <Out> ByVal lpBuffer As StringBuilder,
                                   ByVal nSize As Integer,
                                   ByVal Arguments As IntPtr) As Integer
   End Function
   <DllImport("Advapi32.dll", SetLastError:=True)>
   Private Function RegCloseKey(ByVal hKey As IntPtr) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegCreateKeyExA(ByVal hKey As IntPtr,
                                    ByVal lpSubKey As String,
                                    ByVal Reserved As IntPtr,
                                    ByVal lpClass As String,
                                    ByVal dwOptions As UInteger,
                                    ByVal samDesired As UInteger,
                                    ByVal lpSecurityAttributes As IntPtr,
                                    ByRef phkResult As IntPtr,
                                    ByRef lpdwDisposition As UInteger) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegDeleteKeyA(ByVal hKey As IntPtr,
                                  ByVal lpSubKey As String) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegDeleteValueA(ByVal hKey As IntPtr,
                                    ByVal lpValueName As String) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegEnumKeyExA(ByVal hKey As IntPtr,
                                  ByVal dwIndex As Integer,
                                  ByVal lpName As StringBuilder,
                                  ByRef lpcchName As Integer,
                                  ByVal lpReserved As IntPtr,
                                  ByVal lpClass As StringBuilder,
                                  ByRef lpcchClass As Integer,
                                  ByRef lpftLastWriteTime As FILETIME) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegEnumValueA(ByVal hKey As IntPtr,
                                  ByVal dwIndex As Integer,
                                  ByVal lpValueName As StringBuilder,
                                  ByRef lpcchValueName As Integer,
                                  ByVal lpReserved As IntPtr,
                                  ByRef lpType As UInteger,
                                  ByVal lpData As Byte(),
                                  ByRef lpcbData As Integer) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegOpenKeyExA(hKey As IntPtr,
                                 lpSubKey As String,
                                 ulOptions As UInteger,
                                 samDesired As UInteger,
                                 ByRef phkResult As IntPtr) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegQueryInfoKeyA(hKey As IntPtr,
                                    lpClass As StringBuilder,
                                    ByRef lpcbClass As UInteger,
                                    lpReserved As IntPtr,
                                    ByRef lpcSubKeys As UInteger,
                                    ByRef lpcbMaxSubKeyLen As UInteger,
                                    ByRef lpcbMaxClassLen As UInteger,
                                    ByRef lpcValues As UInteger,
                                    ByRef lpcbMaxValueNameLen As UInteger,
                                    ByRef lpcbMaxValueLen As UInteger,
                                    ByRef lpcbSecurityDescriptor As UInteger,
                                    ByRef lpftLastWriteTime As FILETIME) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegQueryValueExA(ByVal hKey As IntPtr,
                                    ByVal lpValueName As String,
                                    ByVal lpReserved As UInteger,
                                    ByRef lpType As UInteger,
                                    ByVal lpData As StringBuilder,
                                    ByRef lpcbData As Integer) As Integer
   End Function
   <DllImport("Advapi32.dll", CharSet:=CharSet.Ansi, SetLastError:=True)>
   Private Function RegSetValueExA(ByVal hKey As IntPtr,
                                   ByVal lpValueName As String,
                                   ByVal Reserved As UInteger,
                                   ByVal dwType As UInteger,
                                   ByVal lpData As String,
                                   ByVal cbData As Integer) As Integer
   End Function

   'The constants, structures and variables used by this program:
   Public ReadOnly CONFIRMED As Func(Of String, Boolean) = Function(Question As String) MessageBox.Show(Question, My.Application.Info.Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes  'Requests the user to answer a yes/no question and returns the result.
   Public ReadOnly DELETE_KEY As Func(Of String, IntPtr, Integer) = Function(KeyName As String, ParentKeyH As IntPtr) CheckForError(RegDeleteKeyA(ParentKeyH, KeyName), CheckReturnValue:=True)           'Deletes the specified registry key and returns the API call's return value.
   Public ReadOnly DELETE_VALUE As Func(Of String, IntPtr, Integer) = Function(ValueName As String, ParentKeyH As IntPtr) CheckForError(RegDeleteValueA(ParentKeyH, ValueName), CheckReturnValue:=True)   'Deletes the specified registry value and returns the API call's return value.
   Public ReadOnly KEY_STACK As New List(Of String)()                                                                                                                                                                                               'Contains a stack of parent keys.
   Public ReadOnly NUMERIC As Func(Of UInteger, Boolean) = Function(ValueType As UInteger) {REG_BINARY, REG_DWORD, REG_DWORD_BIG_ENDIAN, REG_QWORD}.Contains(ValueType)                                                                             'Indicates whether the specified value type is numeric.
   Public ReadOnly PROGRAM_INFORMATION As String = $"{My.Application.Info.Title} v{My.Application.Info.Version} - by: {My.Application.Info.CompanyName}, {My.Application.Info.Copyright}"                                                           'Contains the program's information.
   Private Const ESCAPE_CHARACTER As Char = "/"c                       'Defines the escape character used when escaping registry values.
   Private ReadOnly HKEY_CLASSES_ROOT As New IntPtr(&H80000000I)       'Defines the HKEY_CLASSES registry hive key handle.
   Private ReadOnly HKEY_CURRENT_CONFIG As New IntPtr(&H80000005I)     'Defines the HKEY_CURRENT_CONFIG registry hive key handle.
   Private ReadOnly HKEY_CURRENT_USER As New IntPtr(&H80000001I)       'Defines the HKEY_CURRENT_USER registry hive key handle.
   Private ReadOnly HKEY_DYN_DATA As New IntPtr(&H80000006I)           'Defines the HKEY_DYN_DATA registry hive key handle.
   Private ReadOnly HKEY_LOCAL_MACHINE As New IntPtr(&H80000002I)      'Defines the HKEY_LOCAL_MACHINE registry hive key handle.
   Private ReadOnly HKEY_PERFORMANCE_DATA As New IntPtr(&H80000004I)   'Defines the HKEY_PERFORMANCE registry hive key handle.
   Private ReadOnly HKEY_USERS As New IntPtr(&H80000003I)              'Defines the HKEY_USERS registry hive key handle.
   Private Const MAX_LONG_STRING As Integer = &HFFFF%                  'Defines the maximum length in bytes allowed for a long string.
   Private Const MAX_SHORT_STRING As Integer = &HFF%                   'Defines the maximum length in bytes allowed for a short string.

   'This structure defines hive key information.
   Private Structure HiveKeyStr
      Public KeyName As String       'Defines a hive key's name.
      Public PredefinedH As IntPtr   'Defines a hive key's predefined handle.
   End Structure

   'This structure defines registry key information.
   Public Structure KeyStr
      Public KeyAccessible As Boolean   'Indicates whether a key is accessible.
      Public KeyClass As String         'Defines a key's class.
      Public KeyDateTime As FILETIME    'Defines a key's modification/creation date and time.
      Public KeyName As String          'Defines a key's name.
   End Structure

   'This structure defines registry value information.
   Public Structure ValueStr
      Public ValueData As String     'Defines a value's data.
      Public ValueName As String     'Defines a value's name.
      Public ValueType As UInteger   'Defines a value's data type.
   End Structure

   Private ReadOnly HIVE_KEYS As New List(Of HiveKeyStr) From {
      New HiveKeyStr() With {.KeyName = "HKEY_CLASSES_ROOT", .PredefinedH = HKEY_CLASSES_ROOT},
      New HiveKeyStr() With {.KeyName = "HKEY_CURRENT_CONFIG", .PredefinedH = HKEY_CURRENT_CONFIG},
      New HiveKeyStr() With {.KeyName = "HKEY_CURRENT_USER", .PredefinedH = HKEY_CURRENT_USER},
      New HiveKeyStr() With {.KeyName = "HKEY_DYN_DATA", .PredefinedH = HKEY_DYN_DATA},
      New HiveKeyStr() With {.KeyName = "HKEY_LOCAL_MACHINE", .PredefinedH = HKEY_LOCAL_MACHINE},
      New HiveKeyStr() With {.KeyName = "HKEY_PERFORMANCE_DATA", .PredefinedH = HKEY_PERFORMANCE_DATA},
      New HiveKeyStr() With {.KeyName = "HKEY_USERS", .PredefinedH = HKEY_USERS}
   } 'Contains the predefined hive keys.

   'This procedure checks whether an error occurred during the most recent Windows API call and returns the API call's return value.
   Public Function CheckForError(ReturnValue As Integer, Optional CheckReturnValue As Boolean = False, Optional Ignored As Integer = ERROR_SUCCESS) As Integer
      GetLastWin32Error()

      Try
         Dim Description As StringBuilder = Nothing
         Dim ErrorCode As Integer = GetLastWin32Error()
         Dim Length As New Integer
         Dim Message As String = Nothing

         If CheckReturnValue Then
            ErrorCode = ReturnValue
         End If

         If Not (ErrorCode = ERROR_SUCCESS OrElse ErrorCode = Ignored) Then
            Description = New StringBuilder(MAX_LONG_STRING)
            Length = FormatMessageA(FORMAT_MESSAGE_FROM_SYSTEM Or FORMAT_MESSAGE_IGNORE_INSERTS, IntPtr.Zero, CUInt(ErrorCode), 0UI, Description, Description.Capacity, IntPtr.Zero)
            Message = If(Length = 0, "No description.", Description.ToString().TrimEnd(ToChar(&H0%)))
            Message = $"API error code: {ErrorCode} - {Message}"
            If Not CheckReturnValue Then
               Message = $"{Message}{NewLine}Return value: {ReturnValue}"
            End If

            If MessageBox.Show(Message, "API Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) = DialogResult.Cancel Then
               [Exit](0)
            End If
         End If

         Return ReturnValue
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure closes the specified registry key and returns the API call's return value.
   Public Function CloseKey(KeyH As IntPtr?) As Integer
      Try
         Dim ReturnValue As Integer = ERROR_SUCCESS

         If KeyH IsNot Nothing AndAlso Not HIVE_KEYS.Any(Function(HiveKey) HiveKey.PredefinedH = KeyH.Value) Then
            ReturnValue = CheckForError(RegCloseKey(KeyH.Value), CheckReturnValue:=True)
         End If

         Return ReturnValue
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure creates the specified registry key and returns the API call's return value.
   Public Function CreateKey(Key As KeyStr, ParentKeyH As IntPtr, Optional ByRef Disposition As UInteger = Nothing) As Integer
      Try
         Dim KeyH As IntPtr = Nothing
         Dim ReturnValue As New Integer
         Dim SecurityAttributes As SECURITY_ATTRIBUTES = GetSecurityAttributes()
         Dim SecurityAttributesP As IntPtr = AllocHGlobal(SizeOf(SecurityAttributes))

         StructureToPtr(SecurityAttributes, SecurityAttributesP, fDeleteOld:=False)
         ReturnValue = CheckForError(RegCreateKeyExA(ParentKeyH, Key.KeyName, IntPtr.Zero, Key.KeyClass, REG_OPTION_NON_VOLATILE, KEY_ALL_ACCESS, SecurityAttributesP, KeyH, Disposition), CheckReturnValue:=True)
         FreeHGlobal(SecurityAttributesP)

         If Not KeyH = IntPtr.Zero Then CloseKey(KeyH)

         Return ReturnValue
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure displays any exceptions that are thrown.
   Public Sub DisplayException(ExceptionO As Exception)
      Dim Description As String = ExceptionO.Message
      Dim ErrorCode As Integer = ExceptionO.HResult

      Try
         If MessageBox.Show($"{Description}{NewLine}Error code: {ErrorCode}", My.Application.Info.Title, MessageBoxButtons.OKCancel, MessageBoxIcon.Error) = DialogResult.Cancel Then
            Application.Exit()
         End If
      Catch
         Application.Exit()
      End Try
   End Sub

   'This procedure converts non-displayable characters in the specified text to escape sequences and returns the result.
   Public Function Escape(Text As String, Optional EscapeAll As Boolean = False) As String
      Try
         Dim Character As New Char
         Dim Escaped As New StringBuilder
         Dim Index As Integer = 0
         Dim NextCharacter As New Char

         Do Until Index > Text.Length - 1
            Character = Text.Chars(Index)
            If Index < Text.Length - 1 Then NextCharacter = Text.Chars(Index + 1)

            If EscapeAll Then
               Escaped.Append($"{ESCAPE_CHARACTER}{ToInt32(Character).ToString("X2")}")
            Else
               If Character = ESCAPE_CHARACTER Then
                  Escaped.Append(New String(ESCAPE_CHARACTER, 2))
               ElseIf Character = ToChar(&H9%) Or Character >= " "c Then
                  Escaped.Append(Character)
               Else
                  Escaped.Append($"{ESCAPE_CHARACTER}{ToInt32(Character).ToString("X2")}")
               End If
            End If

            Index += 1
         Loop

         Return Escaped.ToString()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure checks whether the return value for escape sequence procedures indicates an error and returns the result.
   Public Function EscapeSequenceError(ErrorAt As Integer) As Boolean
      Try
         Dim EscapeError As Boolean = (ErrorAt > 0)

         If EscapeError Then MessageBox.Show($"Bad escape sequence at character #{ErrorAt}.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

         Return EscapeError
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure converts the specified date and time to text and returns the result.
   Public Function FileTimeToText(FileDateTime As FILETIME) As String
      Try
         Dim Text As New StringBuilder

         With New DateTime(New Date(1601, 1, 1).Ticks + (FileDateTime.dwLowDateTime Or (CLng(FileDateTime.dwHighDateTime) << &H20%)))
            Text.Append($"{ .Year.ToString("D4")}-")
            Text.Append($"{ .Month.ToString("D2")}-")
            Text.Append($"{ .Day.ToString("D2")} ")
            Text.Append($"{ .Hour.ToString("D2")}:")
            Text.Append($"{ .Minute.ToString("D2")}:")
            Text.Append($"{ .Second.ToString("D2")}")
         End With

         Return Text.ToString()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the specified registry key.
   Public Function GetKey(KeyName As String, ParentKeyH As IntPtr) As KeyStr
      Try
         Dim Key As New KeyStr
         Dim KeyH As IntPtr = OpenKey(KeyName, ParentKeyH)
         Dim KeyClass As New StringBuilder(MAX_SHORT_STRING)
         Dim ClassLength As Integer = KeyClass.Length
         Dim KeyDateTime As New FILETIME
         Dim ReturnValue As New Integer

         If Not KeyH = IntPtr.Zero Then
            ReturnValue = CheckForError(RegQueryInfoKeyA(KeyH, KeyClass, CUInt(ClassLength), IntPtr.Zero, 0UI, 0UI, 0UI, 0UI, 0UI, 0UI, 0UI, KeyDateTime), CheckReturnValue:=True, Ignored:=ERROR_INVALID_PARAMETER)

            If ReturnValue = ERROR_INVALID_PARAMETER Then
               ReturnValue = CheckForError(RegQueryInfoKeyA(KeyH, Nothing, 0UI, IntPtr.Zero, 0UI, 0UI, 0UI, 0UI, 0UI, 0UI, 0UI, KeyDateTime), CheckReturnValue:=True, Ignored:=ERROR_INVALID_PARAMETER)
               ClassLength = 0
               KeyClass = Nothing
            End If
            CloseKey(KeyH)

            With Key
               .KeyAccessible = Not (ReturnValue = ERROR_ACCESS_DENIED)
               .KeyClass = KeyClass.ToString().TrimEnd(ToChar(&H0%))
               .KeyDateTime.dwHighDateTime = KeyDateTime.dwHighDateTime
               .KeyDateTime.dwLowDateTime = KeyDateTime.dwLowDateTime
               .KeyName = KeyName
            End With
         End If

         Return Key
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the information for the specified registry key.
   Public Function GetKeyInformation(KeyName As String, KeyIndex As Integer) As KeyStr
      Try
         Dim Key As New KeyStr
         Dim ParentKeyH As IntPtr? = WalkKeyStack()

         If ParentKeyH IsNot Nothing AndAlso KeyIndex > 0 Then
            Key = GetKey(KeyName, ParentKeyH.Value)
         End If

         CloseKey(ParentKeyH)

         Return Key
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function


   'This procedure returns the registry keys contained by the specified key.
   Public Function GetKeys(Optional ParentKeyH As IntPtr? = Nothing) As List(Of KeyStr)
      Try
         Dim ClassLength As New Integer
         Dim HiveKeyIndex As Integer = 0
         Dim HiveKeyH As New IntPtr?
         Dim KeyClass As New StringBuilder(MAX_SHORT_STRING)
         Dim KeyDateTime As New FILETIME
         Dim KeyH As New IntPtr
         Dim KeyIndex As New Integer
         Dim KeyName As New StringBuilder(MAX_SHORT_STRING)
         Dim Keys As New List(Of KeyStr)
         Dim NameLength As New Integer
         Dim ReturnValue As New Integer

         If ParentKeyH Is Nothing Then
            Do
               HiveKeyH = If(HiveKeyIndex < HIVE_KEYS.Count, HIVE_KEYS(HiveKeyIndex).PredefinedH, Nothing)
               If HiveKeyH IsNot Nothing Then
                  ReturnValue = RegOpenKeyExA(HiveKeyH.Value, Nothing, 0UI, KEY_ALL_ACCESS Or KEY_WOW64_64KEY, KeyH)
                  Select Case CUInt(ReturnValue)
                     Case ERROR_SUCCESS
                        CloseKey(KeyH)
                        Keys.Add(New KeyStr With {
                           .KeyAccessible = True,
                           .KeyClass = Nothing,
                           .KeyDateTime = New FILETIME With {.dwHighDateTime = 0, .dwLowDateTime = 0},
                           .KeyName = HIVE_KEYS(HiveKeyIndex).KeyName
                        })
                     Case Not ERROR_CALL_NOT_IMPLEMENTED, Not ERROR_INVALID_HANDLE
                        CheckForError(ReturnValue, CheckReturnValue:=True)
                  End Select
               End If
               HiveKeyIndex += 1
            Loop Until HiveKeyH Is Nothing OrElse HiveKeyIndex >= HIVE_KEYS.Count
         Else
            KeyIndex = 0
            Do
               ClassLength = KeyClass.Capacity
               NameLength = KeyName.Capacity

               ReturnValue = CheckForError(RegEnumKeyExA(ParentKeyH.Value, KeyIndex, KeyName, NameLength, IntPtr.Zero, KeyClass, ClassLength, KeyDateTime), CheckReturnValue:=True, Ignored:=ERROR_NO_MORE_ITEMS)
               If ReturnValue = ERROR_SUCCESS Then
                  Keys.Add(New KeyStr With {
                     .KeyAccessible = (Not (ReturnValue = ERROR_ACCESS_DENIED)),
                     .KeyClass = KeyClass.ToString().TrimEnd(ToChar(&H0%)),
                     .KeyDateTime = KeyDateTime,
                     .KeyName = KeyName.ToString().TrimEnd(ToChar(&H0%))
                  })
                  KeyIndex += 1
               End If
            Loop Until ReturnValue = ERROR_NO_MORE_ITEMS
         End If

         Return Keys
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure manages and returns the security attributes used to access the registry.
   Private Function GetSecurityAttributes() As SECURITY_ATTRIBUTES
      Try
         Static CurrentAttributes As New SECURITY_ATTRIBUTES

         With CurrentAttributes
            If .nLength = 0 Then
               .bInheritHandle = True
               .lpSecurityDescriptor = IntPtr.Zero
               .nLength = CUInt(SizeOf(CurrentAttributes))
            End If
         End With

         Return CurrentAttributes
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the specified registry value.
   Public Function GetValue(ValueName As String, ParentKeyH As IntPtr) As ValueStr
      Try
         Dim ReturnValue As New Integer
         Dim Value As New ValueStr
         Dim ValueData As New StringBuilder(MAX_LONG_STRING)
         Dim DataLength As Integer = ValueData.Capacity
         Dim ValueType As New UInteger

         ReturnValue = CheckForError(RegQueryValueExA(ParentKeyH, ValueName, 0UI, ValueType, ValueData, DataLength), CheckReturnValue:=True)
         If ReturnValue = ERROR_SUCCESS Then
            If Not NUMERIC(ValueType) AndAlso DataLength > 0 Then DataLength -= 1
            Value.ValueData = ValueData.ToString().Substring(0, DataLength)
            Value.ValueName = ValueName
            Value.ValueType = ValueType
         Else
            Value.ValueData = Nothing
            Value.ValueName = Nothing
            Value.ValueType = REG_NONE
         End If

         Return Value
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the registry values contained by the specified key.
   Public Function GetValues(ParentKeyH As IntPtr?) As List(Of ValueStr)
      Try
         Dim Data As String = String.Empty
         Dim DataLength As New Integer
         Dim HiveKeyH As New IntPtr
         Dim Index As New Integer
         Dim NameLength As New Integer
         Dim ReturnValue As New Integer
         Dim ValueData() As Byte = {}
         Dim ValueName As New StringBuilder(MAX_SHORT_STRING)
         Dim Values As New List(Of ValueStr)
         Dim ValueType As New UInteger

         Values.Clear()

         If ParentKeyH IsNot Nothing Then
            Index = 0
            Do
               ReDim ValueData(0 To MAX_LONG_STRING - 1)
               DataLength = ValueData.Count
               ValueName = New StringBuilder(MAX_SHORT_STRING)
               NameLength = ValueName.Capacity
               ReturnValue = CheckForError(RegEnumValueA(ParentKeyH.Value, Index, ValueName, NameLength, IntPtr.Zero, ValueType, ValueData, DataLength), CheckReturnValue:=True, Ignored:=ERROR_NO_MORE_ITEMS)
               If Not NUMERIC(ValueType) AndAlso DataLength > 0 Then DataLength -= 1

               If DataLength <= 0 Then
                  Data = String.Empty
               Else
                  ReDim Preserve ValueData(0 To DataLength - 1)

                  If NUMERIC(ValueType) Then
                     Data = New String((From ByteO In ValueData Select ToChar(ByteO)).ToArray())
                  Else
                     Data = New String((From ByteO In ValueData Select If(ByteO = &H0%, Nothing, ToChar(ByteO))).ToArray())
                  End If
               End If

               If ReturnValue = ERROR_SUCCESS Then
                  Values.Add(New ValueStr With {
                     .ValueData = Data,
                     .ValueName = ValueName.ToString().TrimEnd(ToChar(&H0%)),
                     .ValueType = ValueType
                  })
                  Index += 1
               End If
            Loop Until ReturnValue = ERROR_NO_MORE_ITEMS
         End If

         Return Values
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure opens the registry key under the specified key with the specified name and returns its handle.
   Private Function OpenKey(ChildKeyName As String, Optional ParentKeyH As IntPtr? = Nothing) As IntPtr
      Dim KeyH As New IntPtr

      If ParentKeyH Is Nothing Then
         KeyH = HIVE_KEYS.FirstOrDefault(Function(HiveKey) HiveKey.KeyName = ChildKeyName).PredefinedH
      Else
         CheckForError(RegOpenKeyExA(ParentKeyH.Value, ChildKeyName, 0UI, KEY_ALL_ACCESS Or KEY_WOW64_64KEY, KeyH), CheckReturnValue:=True)
      End If

      Return KeyH
   End Function

   'This procedure returns the selected key's handle.
   Public Function OpenSelectedKey(SelectedKeyName As String, SelectedKeyIndex As Integer) As IntPtr?
      Try
         Dim ParentKeyH As New IntPtr?

         If SelectedKeyIndex >= 0 Then
            If KEY_STACK.Any AndAlso (SelectedKeyIndex = 0) Then
               KEY_STACK.RemoveAt(KEY_STACK.Count - 1)
            Else
               KEY_STACK.Add(SelectedKeyName)
            End If

            ParentKeyH = WalkKeyStack()
         End If

         Return ParentKeyH
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the path to the selected registry key.
   Public Function KeyStackToText() As String
      Try
         Dim Text As New StringBuilder("\"c)

         KEY_STACK.ToList.ForEach(Sub(Key) If Not String.IsNullOrEmpty(Key) Then Text.Append($"{Key}\"))

         Return Text.ToString()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure pads the specified registry value's data if required and returns the result.
   Private Function PadData(Value As ValueStr) As String
      Try
         Dim PaddedData As String = Value.ValueData

         Select Case Value.ValueType
            Case REG_DWORD
               PaddedData = $"{New String(ToChar(&H0%), &H4% - PaddedData.Length)}{PaddedData}"
            Case REG_DWORD_BIG_ENDIAN
               PaddedData = $"{PaddedData}{New String(ToChar(&H0%), &H4% - PaddedData.Length)}"
            Case REG_QWORD
               PaddedData = $"{PaddedData}{New String(ToChar(&H0%), &H8% - PaddedData.Length)}"
         End Select

         Return PaddedData
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      Finally
         Value.ValueType = REG_NONE
      End Try

      Return Nothing
   End Function

   'This procedure creates/modifies the specified registry value and returns the API call's return value.
   Public Function SetValue(Value As ValueStr, ParentKeyH As IntPtr) As Integer
      Try
         Dim DataLength As New Integer
         Dim ReturnValue As New Integer

         With Value
            If NUMERIC(.ValueType) Then
               .ValueData = PadData(Value)
               DataLength = .ValueData.Length
            Else
               DataLength = .ValueData.Length + 1
            End If

            If Not Value.ValueType = REG_NONE Then
               ReturnValue = CheckForError(RegSetValueExA(ParentKeyH, .ValueName, 0UI, .ValueType, .ValueData, DataLength), CheckReturnValue:=True)
            End If
         End With

         Return ReturnValue
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure displays the input dialog and returns the user's input.
   Public Function ShowInputDialog(Optional Prompt As String = Nothing, Optional Input As String = Nothing, Optional ByRef Button As DialogResult = Nothing) As String
      Try
         Dim Text As String = Nothing

         With New InputDialog(Prompt, Input)
            Button = .ShowDialog()
            Text = .TextBox.Text
         End With

         Return If(Button = DialogResult.Cancel, Nothing, Text)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the specified text with any escape sequences converted to characters.
   Public Function Unescape(Text As String, Optional UnescapeAll As Boolean = False, Optional ByRef ErrorAt As Integer = 0) As String
      Try
         Dim Character As New Char
         Dim CharacterCode As New Integer
         Dim Index As Integer = 0
         Dim NextCharacter As New Char
         Dim Unescaped As New StringBuilder

         ErrorAt = 0

         Do Until Index >= Text.Length OrElse ErrorAt > 0
            Character = Text.Chars(Index)
            If Index < Text.Length - 1 Then NextCharacter = Text.Chars(Index + 1) Else NextCharacter = Nothing

            If Character = ESCAPE_CHARACTER Then
               If NextCharacter = ESCAPE_CHARACTER Then
                  Unescaped.Append(Character)
                  Index += 1
               Else
                  If NextCharacter = Nothing Then
                     ErrorAt = Index + 1
                  Else
                     If Index < Text.Length - 2 AndAlso Integer.TryParse(Text.Substring(Index + 1, 2), NumberStyles.HexNumber, Nothing, CharacterCode) Then
                        Unescaped.Append(ToChar(CharacterCode))
                        Index += 2
                     Else
                        ErrorAt = Index + 1
                     End If
                  End If
               End If
            Else
               If UnescapeAll Then
                  ErrorAt = Index
               Else
                  Unescaped.Append(Character)
               End If
            End If
            Index += 1
         Loop

         Return Unescaped.ToString()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure updates the specified value table.
   Public Sub UpdateValueTable(ValueTable As DataGridView, Values As List(Of ValueStr))
      Try
         If ValueTable IsNot Nothing Then
            With ValueTable
               .Enabled = False
               .Rows.Clear()

               If Values.Any Then
                  For Each Value As ValueStr In (From Item In Values Order By Item.ValueName)
                     If Value.ValueName = Nothing Then
                        .DefaultCellStyle.BackColor = Color.Cyan
                        .Rows.Add(ValueTypeName(Value.ValueType), "(Default)", Escape(Value.ValueData, EscapeAll:=NUMERIC(Value.ValueType)))
                     Else
                        .Rows.Add(ValueTypeName(Value.ValueType), Value.ValueName, Escape(Value.ValueData, EscapeAll:=NUMERIC(Value.ValueType)))
                     End If
                  Next Value
               End If
            End With
         End If

         If ValueTable IsNot Nothing Then ValueTable.Enabled = True
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure returns whether the specified registry value exists.
   Public Function ValueExists(ValueName As String, ParentKeyH As IntPtr) As Boolean
      Try
         Dim ReturnValue As Integer = RegQueryValueExA(ParentKeyH, ValueName, 0UI, 0UI, Nothing, 0UI)

         If Not (ReturnValue = ERROR_FILE_NOT_FOUND OrElse ReturnValue = ERROR_MORE_DATA) Then CheckForError(ReturnValue, CheckReturnValue:=True)

         Return Not (ReturnValue = ERROR_FILE_NOT_FOUND)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function
   'This procedure returns the name of the specified registry value type.
   Private Function ValueTypeName(ValueType As UInteger) As String
      Try
         Dim TypeName As String = Nothing

         Select Case ValueType
            Case REG_BINARY
               TypeName = "REG_BINARY"
            Case REG_DWORD
               TypeName = "REG_DWORD"
            Case REG_DWORD_BIG_ENDIAN
               TypeName = "REG_DWORD_BIG_ENDIAN"
            Case REG_EXPAND_SZ
               TypeName = "REG_EXPAND_SZ"
            Case REG_LINK
               TypeName = "REG_LINK"
            Case REG_MULTI_SZ
               TypeName = "REG_MULTI_SZ"
            Case REG_QWORD
               TypeName = "REG_QWORD"
            Case REG_SZ
               TypeName = "REG_SZ"
            Case Else
               TypeName = CStr(ValueType)
         End Select

         Return TypeName
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns a list of all registry data type names.
   Public Function ValueTypeNames(Optional Delimiter As String = Nothing) As String
      Try
         Static DataTypes As New StringBuilder

         If DataTypes.ToString() = Nothing Then
            If Delimiter Is Nothing Then
               Delimiter = NewLine
            End If
            For Each DataType As UInteger In {REG_SZ, REG_EXPAND_SZ, REG_BINARY, REG_DWORD, REG_DWORD_BIG_ENDIAN, REG_LINK, REG_MULTI_SZ, REG_QWORD}
               DataTypes.Append($"{DataType.ToString()} - {ValueTypeName(DataType)} {Delimiter}")
            Next DataType
         End If

         Return DataTypes.ToString()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure returns the handle of the last key on the stack.
   Public Function WalkKeyStack() As IntPtr?
      Try
         Dim ChildKeyH As New IntPtr
         Dim ChildKeyName As String = Nothing
         Dim Index As Integer = 0
         Dim ParentKeyH As New IntPtr?

         Do
            If Index >= KEY_STACK.Count Then Exit Do
            ChildKeyName = KEY_STACK(Index)
            If ChildKeyName IsNot Nothing Then
               ChildKeyH = OpenKey(ChildKeyName, ParentKeyH)
               If Not ChildKeyH = IntPtr.Zero Then
                  CloseKey(ParentKeyH)
                  ParentKeyH = ChildKeyH
                  Index += 1
               End If
            End If
         Loop Until ChildKeyH = IntPtr.Zero OrElse ChildKeyName = Nothing

         Return ParentKeyH
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function
End Module
