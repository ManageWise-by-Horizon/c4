using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ProfileComponents
    {
        private readonly C4 c4;

        // Components del Profile Service
        public Component ProfileController { get; private set; }
        public Component PreferencesController { get; private set; }
        public Component WebSocketHandler { get; private set; }
        public Component ProfileRepository { get; private set; }

        public ProfileComponents(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // Buscar el contenedor Profile Service
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var profileService = scrumPlatform.Containers.First(c => c.Name == "Profile Service");

            // Crear componentes del Profile Service
            ProfileController = profileService.AddComponent(
                "Profile Controller",
                "CRUD de perfiles de usuario",
                "Spring Boot Controller"
            );
            ProfileController.AddTags("Profile Controller");

            PreferencesController = profileService.AddComponent(
                "Preferences Controller",
                "Gestión de preferencias y configuraciones",
                "Spring Boot Controller"
            );
            PreferencesController.AddTags("Profile Controller");

            WebSocketHandler = profileService.AddComponent(
                "WebSocket Handler",
                "Sincronización en tiempo real de preferencias",
                "STOMP over SockJS"
            );
            WebSocketHandler.AddTags("WebSocket Handler");

            ProfileRepository = profileService.AddComponent(
                "Profile Repository",
                "Acceso a datos de perfiles en BD centralizada",
                "Spring Data JPA"
            );
            ProfileRepository.AddTags("Profile Repository");
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var iamService = scrumPlatform.Containers.First(c => c.Name == "IAM Service");

            // Relaciones entre componentes del Profile Service
            ProfileController.Uses(ProfileRepository, "CRUD de perfiles");
            PreferencesController.Uses(ProfileRepository, "Gestiona preferencias");
            
            // WebSocket Handler se comunica con los controllers y repository
            WebSocketHandler.Uses(ProfileRepository, "Sincroniza preferencias en tiempo real");
            WebSocketHandler.Uses(PreferencesController, "Notifica cambios de preferencias");
            
            // Los controllers notifican cambios via WebSocket
            ProfileController.Uses(WebSocketHandler, "Notifica cambios de perfil");
            PreferencesController.Uses(WebSocketHandler, "Notifica cambios de preferencias");

            // Relación con la base de datos
            ProfileRepository.Uses(centralDatabase, "Lee y escribe perfiles y preferencias", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(ProfileController, "Envía solicitudes de gestión de perfiles", "HTTP/REST");
            apiGateway.Uses(PreferencesController, "Envía solicitudes de preferencias", "HTTP/REST");

            // Relación con Message Queue para eventos de cambio de plan
            ProfileController.Uses(messageQueue, "Publica eventos de cambio de plan de suscripción", "JMS");

            // Relación con IAM Service para validación de permisos
            ProfileController.Uses(iamService, "Valida permisos de acceso al perfil", "HTTP/REST");
            PreferencesController.Uses(iamService, "Valida permisos para modificar preferencias", "HTTP/REST");

            // Relaciones adicionales para flujos completos
            WebSocketHandler.Uses(ProfileController, "Solicita información de perfil para sincronización");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Estilos específicos para componentes del Profile Service
            styles.Add(new ElementStyle("Profile Controller") { 
                Background = "#1e88e5", 
                Color = "#ffffff",
                Shape = Shape.RoundedBox 
            });
            
            styles.Add(new ElementStyle("WebSocket Handler") { 
                Background = "#7b1fa2", 
                Color = "#ffffff",
                Shape = Shape.RoundedBox 
            });
            
            styles.Add(new ElementStyle("Profile Repository") { 
                Background = "#00897b", 
                Color = "#ffffff",
                Shape = Shape.Cylinder 
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var profileService = scrumPlatform.Containers.First(c => c.Name == "Profile Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                profileService,
                "ProfileComponents",
                "Componentes del servicio de Profile and Preferences"
            );

            // Agregar todos los componentes del Profile Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var iamService = scrumPlatform.Containers.First(c => c.Name == "IAM Service");
            
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(messageQueue);
            componentView.Add(iamService);


        }
    }
}
