using Avalonia;
using Avalonia.Controls;
using Material.Icons.Avalonia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HotelStatistics.MacUI.Expand
{
    internal class MaterialIconExpand
    {

        /// <summary>
        /// Command AttachedProperty definition
        /// indicates ....
        /// </summary>
        public static readonly AttachedProperty<ICommand> CommandProperty =
            AvaloniaProperty.RegisterAttached<MaterialIcon, StyledElement, ICommand>("Command", coerce: CommandChange);

        private static ICommand CommandChange(AvaloniaObject @object, ICommand command)
        {
            if (@object is not MaterialIcon  icon) return null;
            icon.PointerEntered += (sender, args) =>
            {
                var v = icon.GetValue(CommandParameterProperty);
                command.Execute(v);
            };
            return command;
        }

        /// <summary>
        /// Accessor for Attached property <see cref="CommandProperty"/>.
        /// </summary>
        /// <param name="element">Target element</param>
        /// <param name="value">The value to set  <see cref="CommandProperty"/>.</param>
        public static void SetCommand(StyledElement element, ICommand value) =>
            element.SetValue(CommandProperty, value);

        /// <summary>
        /// Accessor for Attached property <see cref="CommandProperty"/>.
        /// </summary>
        /// <param name="element">Target element</param>
        public static ICommand GetCommand(StyledElement element) =>
            element.GetValue(CommandProperty);




        public static readonly AttachedProperty<Visual> CommandParameterProperty =
            AvaloniaProperty.RegisterAttached<MaterialIcon, StyledElement, Visual>("CommandParameter");

        /// <summary>
        /// Accessor for Attached property <see cref="CommandProperty"/>.
        /// </summary>
        /// <param name="element">Target element</param>
        /// <param name="value">The value to set  <see cref="CommandProperty"/>.</param>
        public static void SetCommandParameter(StyledElement element, Visual value) =>
            element.SetValue(CommandParameterProperty, value);

        /// <summary>
        /// Accessor for Attached property <see cref="CommandProperty"/>.
        /// </summary>
        /// <param name="element">Target element</param>
        public static Visual GetCommandParameter(StyledElement element) =>
            element.GetValue(CommandParameterProperty);
    }
}
