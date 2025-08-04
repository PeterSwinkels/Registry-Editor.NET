'This class's imports and settings.
Option Compare Binary
Option Explicit On
Option Infer Off
Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Environment
Imports System.Linq
Imports System.Windows.Forms

'This class contains the Registry Editor window.
Public Class InterfaceWindow
   'This enumeration contains a list of actions that can be performed on keys and/or values.
   Private Enum ActionsE As Integer
      ActionCreate         'Defines the create key/value action.
      ActionDelete         'Defines the delete key/value action.
      ActionModify         'Defines the modify value action.
   End Enum

   'This procedure initializes this window
   Public Sub New()
      Try
         InitializeComponent()

         Me.Text = PROGRAM_INFORMATION
         Me.Size = New Size(CInt(My.Computer.Screen.WorkingArea.Width / 2), CInt(My.Computer.Screen.WorkingArea.Height / 2))

         DisplayKeySubkeys()
         DisplayKeyValuesAndInformation()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure displays the selected registry key's subkeys.
   Private Sub DisplayKeySubkeys()
      Try
         Dim Keys As New List(Of KeyStr)
         Dim ParentKeyH As New IntPtr?

         Me.Cursor = Cursors.WaitCursor

         ParentKeyH = OpenSelectedKey(If(KeyListBox.SelectedIndex < 0, Nothing, KeyListBox.Items(KeyListBox.SelectedIndex).ToString()), KeyListBox.SelectedIndex)
         Keys = GetKeys(ParentKeyH)
         CloseKey(ParentKeyH)

         UpdateKeyList(KeyListBox, Keys, ParentKeyH)
         KeyPathBox.Text = $"Path: ""{KeyStackToText()}"""

         Me.Cursor = Cursors.Default
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure displays the selected registry key's information and values.
   Private Sub DisplayKeyValuesAndInformation()
      Try
         Dim Key As New KeyStr
         Dim ParentKeyH As New IntPtr?
         Dim Values As New List(Of ValueStr)

         Me.Cursor = Cursors.WaitCursor

         If ((Not KEY_STACK.Any) AndAlso KeyListBox.SelectedIndex >= 0) OrElse (KeyListBox.SelectedIndex > 0) Then
            Key = GetKeyInformation(KeyListBox.Items(KeyListBox.SelectedIndex).ToString(), KeyListBox.SelectedIndex)
            With Key
               If .KeyAccessible Then
                  KeyInformationBox.Text = $"Class: ""{ .KeyClass}"" - Date: {FileTimeToText(.KeyDateTime)}"
                  KEY_STACK.Add(KeyListBox.Items(KeyListBox.SelectedIndex).ToString())

                  ParentKeyH = WalkKeyStack()
                  KEY_STACK.RemoveAt(KEY_STACK.Count - 1)
                  Values = GetValues(ParentKeyH)
                  CloseKey(ParentKeyH)
               Else
                  KeyInformationBox.Text = "Cannot access this key."
               End If
            End With
         Else
            KeyInformationBox.Text = "No key selected."
         End If

         UpdateValueTable(ValueTableBox, Values)

         Me.Cursor = Cursors.Default
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure creates/deletes a registry key after requesting the user for input.
   Private Sub EditKey(Action As ActionsE)
      Try
         Dim Disposition As New UInteger
         Dim ErrorAt As New Integer
         Dim Key As New KeyStr
         Dim ParentKeyH As IntPtr? = WalkKeyStack()

         If ParentKeyH Is Nothing OrElse ParentKeyH = IntPtr.Zero Then
            MessageBox.Show("Cannot create/delete a key here.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
         Else
            Select Case Action
               Case ActionsE.ActionCreate
                  Key.KeyName = ShowInputDialog("Key name:")
                  If Key.KeyName IsNot Nothing Then
                     Key.KeyName = Unescape(Key.KeyName, , ErrorAt)
                     If Not (EscapeSequenceError(ErrorAt)) Then
                        Key.KeyClass = ShowInputDialog("Key class:")
                        If Key.KeyClass IsNot Nothing Then
                           Key.KeyClass = Unescape(Key.KeyClass, , ErrorAt)
                           If Not EscapeSequenceError(ErrorAt) Then
                              CreateKey(Key, ParentKeyH.Value, Disposition)
                              If Disposition = REG_OPENED_EXISTING_KEY Then MessageBox.Show($"""{Key.KeyName}"" already exists.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                           End If
                        End If
                     End If
                  End If
               Case ActionsE.ActionDelete
                  If ((Not KEY_STACK.Any) AndAlso KeyListBox.SelectedIndex >= 0) OrElse (KeyListBox.SelectedIndex > 0) Then
                     Key = GetKey(KeyListBox.Items(KeyListBox.SelectedIndex).ToString(), ParentKeyH.Value)
                     If CONFIRMED($"Delete ""{Key.KeyName}""?") Then DELETE_KEY(Key.KeyName, ParentKeyH.Value)
                  End If
            End Select

            UpdateKeyList(KeyListBox, GetKeys(ParentKeyH), ParentKeyH)
         End If

         CloseKey(ParentKeyH)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure performs the specified action on a registry value after requesting the user to specify input.
   Private Sub EditValue(Action As ActionsE)
      Dim ParentKeyH As New IntPtr?

      Try
         Dim CurrentName As String = Nothing
         Dim Value As New ValueStr

         If (KEY_STACK.Count > 0 AndAlso KEY_STACK.Last = Nothing AndAlso KeyListBox.SelectedIndex >= 0) OrElse (KeyListBox.SelectedIndex > 0) Then
            KEY_STACK.Add(KeyListBox.Items(KeyListBox.SelectedIndex).ToString())
            ParentKeyH = WalkKeyStack()
            KEY_STACK.RemoveAt(KEY_STACK.Count - 1)

            If ParentKeyH Is Nothing OrElse ParentKeyH = IntPtr.Zero Then
               MessageBox.Show("Cannot create/delete/modify a value here.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
               Select Case Action
                  Case ActionsE.ActionCreate
                     Value = RequestValueParameters(Value)

                     If Not Value.ValueType = REG_NONE Then
                        If ValueExists(Value.ValueName, ParentKeyH.Value) Then
                           If CONFIRMED($"Overwrite ""{Value.ValueName}""?") Then
                              SetValue(Value, ParentKeyH.Value)
                           End If
                        Else
                           SetValue(Value, ParentKeyH.Value)
                        End If
                     End If
                  Case ActionsE.ActionDelete
                     If ValueTableBox.SelectedRows.Count > 0 AndAlso ValueTableBox.SelectedRows(0).Index >= 0 Then
                        Value.ValueName = ValueTableBox.CurrentRow.Cells("NameColumn").Value.ToString()

                        If CONFIRMED($"Delete ""{Value.ValueName}""?") Then
                           If ValueTableBox.DefaultCellStyle.BackColor = Color.Cyan Then
                              DELETE_VALUE(Nothing, ParentKeyH.Value)
                           Else
                              DELETE_VALUE(Value.ValueName, ParentKeyH.Value)
                           End If
                        End If
                     Else
                        MessageBox.Show("No value has been selected.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                     End If
                  Case ActionsE.ActionModify
                     If ValueTableBox.SelectedRows.Count > 0 AndAlso ValueTableBox.SelectedRows(0).Index >= 0 Then
                        If ValueTableBox.DefaultCellStyle.BackColor = Color.Cyan Then
                           Value.ValueName = Nothing
                        Else
                           Value.ValueName = ValueTableBox.CurrentRow.Cells("NameColumn").Value.ToString()
                        End If

                        CurrentName = Value.ValueName
                        Value = RequestValueParameters(GetValue(Value.ValueName, ParentKeyH.Value))

                        If Not Value.ValueType = REG_NONE Then
                           SetValue(Value, ParentKeyH.Value)
                           If Not Value.ValueName = CurrentName Then DELETE_VALUE(CurrentName, ParentKeyH.Value)
                        End If
                     Else
                        MessageBox.Show("No value has been selected.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                     End If
               End Select
            End If
         Else
            MessageBox.Show("No subkey has been selected.", My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
         End If

      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      Finally
         CloseKey(ParentKeyH)
         DisplayKeyValuesAndInformation()
      End Try
   End Sub

   'This procedure requests the user to specify the parameters for a value and returns the result.
   Private Function RequestValueParameters(Value As ValueStr) As ValueStr
      Try
         Dim ErrorAt As New Integer
         Dim NewValue As New ValueStr

         With NewValue
            .ValueName = ShowInputDialog("Value name:", If(Value.ValueName Is Nothing, Nothing, Escape(Value.ValueName)))
            If .ValueName Is Nothing Then
               .ValueType = REG_NONE
            Else
               .ValueName = Unescape(.ValueName, , ErrorAt)
               If EscapeSequenceError(ErrorAt) Then
                  .ValueType = REG_NONE
               Else
                  If Not UInteger.TryParse(ShowInputDialog($"Value type:{NewLine}{ValueTypeNames()}", Value.ValueType.ToString()), .ValueType) Then .ValueType = REG_NONE
                  If Not .ValueType = REG_NONE Then
                     .ValueData = ShowInputDialog("Value data:", If(Value.ValueData Is Nothing, Nothing, Escape(Value.ValueData, EscapeAll:=NUMERIC(.ValueType))))
                     If .ValueData Is Nothing Then
                        .ValueType = REG_NONE
                     Else
                        .ValueData = Unescape(.ValueData, UnescapeAll:=NUMERIC(.ValueType), ErrorAt:=ErrorAt)
                        If EscapeSequenceError(ErrorAt) Then .ValueType = REG_NONE
                     End If
                  End If
               End If
            End If
         End With

         Return NewValue
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try

      Return Nothing
   End Function

   'This procedure updates the specified key list.
   Public Sub UpdateKeyList(KeyList As ListBox, Keys As List(Of KeyStr), ParentKeyH As IntPtr?)
      Try
         If KeyList IsNot Nothing Then
            With KeyList
               .Enabled = False
               .Items.Clear()
               If ParentKeyH IsNot Nothing Then .Items.Add("..")

               If Keys.Any Then
                  .Items.AddRange(Keys.Select(Function(Key) Key.KeyName).ToArray())
               End If
            End With
         End If
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      Finally
         If KeyList IsNot Nothing Then
            With KeyList
               .Enabled = True
               If .Visible Then .Focus()
            End With
         End If
      End Try
   End Sub

   'This procedure gives the command to delete a registry key.
   Private Sub DeleteKeyMenu_Click(sender As Object, e As EventArgs) Handles DeleteKeyMenu.Click
      Try
         EditKey(ActionsE.ActionDelete)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to delete a registry value.
   Private Sub DeleteValueMenu_Click(sender As Object, e As EventArgs) Handles DeleteValueMenu.Click
      Try
         EditValue(ActionsE.ActionDelete)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure displays information about this program.
   Private Sub InformationMenu_Click(sender As Object, e As EventArgs) Handles InformationMenu.Click
      Try
         MessageBox.Show(My.Application.Info.Description, My.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Information)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure closes this program when this window is closed.
   Private Sub InterfaceWindow_Closing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
      Try
         e.Cancel = Not CONFIRMED("Close this program?")
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to display the selected registry key's information and values.
   Private Sub KeyListBox_Click(sender As Object, e As EventArgs) Handles KeyListBox.Click, KeyListBox.SelectedIndexChanged
      Try
         DisplayKeyValuesAndInformation()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to display the selected registry key.
   Private Sub KeyListBox_Double_Click(sender As Object, e As EventArgs) Handles KeyListBox.DoubleClick
      Try
         DisplayKeySubkeys()
         DisplayKeyValuesAndInformation()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure handles the user's keystrokes for the registry key list.
   Private Sub KeyListBox_KeyPress(sender As Object, e As KeyEventArgs) Handles KeyListBox.KeyDown
      Try

         Select Case e.KeyCode
            Case Keys.Back
               If KEY_STACK.Any Then
                  KeyListBox.SelectedIndex = 0
                  DisplayKeySubkeys()
                  DisplayKeyValuesAndInformation()
               End If
            Case Keys.Enter
               DisplayKeySubkeys()
               DisplayKeyValuesAndInformation()
         End Select
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to modify a registry value.
   Private Sub ModifyValueMenu_Click(sender As Object, e As EventArgs) Handles ModifyValueMenu.Click
      Try
         EditValue(ActionsE.ActionModify)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to create a new registry key.
   Private Sub NewKeyMenu_Click(sender As Object, e As EventArgs) Handles NewKeyMenu.Click
      Try
         EditKey(ActionsE.ActionCreate)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure gives the command to create a new registry value.
   Private Sub NewValueMenu_Click(sender As Object, e As EventArgs) Handles NewValueMenu.Click
      Try
         EditValue(ActionsE.ActionCreate)
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure closes this program.
   Private Sub QuitMenu_Click(sender As Object, e As EventArgs) Handles QuitMenu.Click
      Try
         Me.Close()
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub

   'This procedure adjust the value table's columns to its new size.
   Private Sub ValueTable_Resize(sender As Object, e As EventArgs) Handles ValueTableBox.Resize
      Try
         For Each Column As DataGridViewColumn In ValueTableBox.Columns
            Column.Width = CInt(ValueTableBox.Width / 3.1)
         Next Column
      Catch ExceptionO As Exception
         DisplayException(ExceptionO)
      End Try
   End Sub
End Class
