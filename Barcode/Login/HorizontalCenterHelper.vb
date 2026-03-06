Module HorizontalCenterHelper

    ''' <summary>
    ''' Returns the Left coordinate to center a control horizontally within a parent
    ''' </summary>
    ''' <param name="parentWidth">Width of the parent container (Form, Panel, etc.)</param>
    ''' <param name="controlWidth">Width of the control to center</param>
    ''' <returns>Left coordinate</returns>
    Public Function GetCenterLeft(ByVal parentWidth As Integer, ByVal controlWidth As Integer) As Integer
        Return (parentWidth - controlWidth) \ 2
    End Function

    ''' <summary>
    ''' Centers a control horizontally inside its parent, keeping its Top unchanged
    ''' </summary>
    ''' <param name="control">The control to center</param>
    ''' <param name="parent">The parent container (Form, Panel, etc.)</param>
    Public Sub CenterHorizontally(ByVal control As Control, ByVal parent As Control)
        control.Left = GetCenterLeft(parent.Width, control.Width)
        ' Top remains unchanged
    End Sub

End Module
