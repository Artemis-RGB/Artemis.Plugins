using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using RGB.NET.Devices.WS281X.Arduino;

namespace Artemis.Plugins.Devices.WS281X.Settings
{
    public class DeviceDefinition : AbstractBindable
    {
        private string _name;
        private string _port;
        private string _hostname;
        private int _speed = ArduinoWS281XDeviceDefinition.DEFAULT_BAUD_RATE;
        private DeviceDefinitionType _type;
        
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public DeviceDefinitionType Type
        {
            get => _type;
            set
            {
                if (SetProperty(ref _type, value))
                    OnPropertyChanged(nameof(SupportHint));
            }
        }

        /// <summary>
        ///     Gets a text explaining why the device can't be used anymore, or <see langword="null" /> if it can be used.
        /// </summary>
        [JsonIgnore]
        public string SupportHint => GetSupportHint(Type);

        public string Port
        {
            get => _port;
            set => SetProperty(ref _port, value);
        }

        public string Hostname
        {
            get => _hostname;
            set => SetProperty(ref _hostname, value);
        }
        public int Speed
        {
            get => _speed;
            set => SetProperty(ref _speed, value);
        }

        /// <summary>
        ///     Gets a text explaining why devices of the given type can't be used anymore, or <see langword="null" /> if they can be used.
        /// </summary>
        public static string GetSupportHint(DeviceDefinitionType? type)
        {
            return type switch
            {
                DeviceDefinitionType.Bitwizard => "Bitwizard devices are no longer supported.",
                DeviceDefinitionType.ESP8266 => "ESP8266 devices are no longer supported by this plugin. Flash WLED onto the device and add it to the WLED plugin instead.",
                _ => null
            };
        }
    }

    public enum DeviceDefinitionType
    {
        Arduino,

        [Description("Bitwizard (no longer supported)")]
        Bitwizard,

        [Description("ESP8266 (no longer supported)")]
        ESP8266
    }


    /// <inheritdoc />
    /// <summary>
    ///     Represents a basic bindable class which notifies when a property value changes.
    /// </summary>
    public abstract class AbstractBindable : IBindable
    {
        #region Events

        /// <summary>
        ///     Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Methods

        /// <summary>
        ///     Checks if the property already matches the desirec value or needs to be updated.
        /// </summary>
        /// <typeparam name="T">Type of the property.</typeparam>
        /// <param name="storage">Reference to the backing-filed.</param>
        /// <param name="value">Value to apply.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual bool RequiresUpdate<T>(ref T storage, T value)
        {
            return !Equals(storage, value);
        }

        /// <summary>
        ///     Checks if the property already matches the desired value and updates it if not.
        /// </summary>
        /// <typeparam name="T">Type of the property.</typeparam>
        /// <param name="storage">Reference to the backing-filed.</param>
        /// <param name="value">Value to apply.</param>
        /// <param name="propertyName">
        ///     Name of the property used to notify listeners. This value is optional
        ///     and can be provided automatically when invoked from compilers that support <see cref="CallerMemberNameAttribute" />
        ///     .
        /// </param>
        /// <returns><c>true</c> if the value was changed, <c>false</c> if the existing value matched the desired value.</returns>
        protected virtual bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (!RequiresUpdate(ref storage, value)) return false;

            storage = value;
            // ReSharper disable once ExplicitCallerInfoArgument
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        ///     Triggers the <see cref="PropertyChanged" />-event when a a property value has changed.
        /// </summary>
        /// <param name="propertyName">
        ///     Name of the property used to notify listeners. This value is optional
        ///     and can be provided automatically when invoked from compilers that support <see cref="CallerMemberNameAttribute" />
        ///     .
        /// </param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

    /// <summary>
    ///     Represents a basic bindable class which notifies when a property value changes.
    /// </summary>
    public interface IBindable : INotifyPropertyChanged
    {
    }
}