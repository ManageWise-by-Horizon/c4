using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class NotificationComponentsDiagram
    {
        private readonly C4 c4;

        // Components del Notification Service
        public Component NotificationController { get; private set; }
        public Component WebSocketNotifier { get; private set; }
        public Component PushNotifier { get; private set; }
        public Component EmailNotifier { get; private set; }
        public Component NotificationRepository { get; private set; }

        public NotificationComponentsDiagram(C4 c4)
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
            // Buscar el contenedor Notification Service
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var notificationService = scrumPlatform.Containers.First(c => c.Name == "Notification Service");

            // Crear componentes del Notification Service
            NotificationController = notificationService.AddComponent(
                "Notification Controller",
                "API para gestión de notificaciones",
                "Spring Boot Controller"
            );

            WebSocketNotifier = notificationService.AddComponent(
                "WebSocket Notifier",
                "Notificaciones en tiempo real via WebSockets",
                "STOMP over SockJS"
            );

            PushNotifier = notificationService.AddComponent(
                "Push Notifier",
                "Notificaciones push para móviles",
                "Spring Service"
            );

            EmailNotifier = notificationService.AddComponent(
                "Email Notifier",
                "Notificaciones por email",
                "Spring Service"
            );

            NotificationRepository = notificationService.AddComponent(
                "Notification Repository",
                "Acceso a datos de notificaciones en BD centralizada",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            
            // Obtener sistemas externos
            var firebase = c4.Model.SoftwareSystems.First(s => s.Name == "Firebase Cloud Messaging");
            var emailProvider = c4.Model.SoftwareSystems.First(s => s.Name == "Email Provider");

            // Relaciones entre componentes del Notification Service
            NotificationController.Uses(NotificationRepository, "CRUD de notificaciones");
            NotificationController.Uses(WebSocketNotifier, "Envía notificaciones en tiempo real");
            NotificationController.Uses(PushNotifier, "Solicita notificaciones push");
            NotificationController.Uses(EmailNotifier, "Solicita notificaciones por email");
            
            // WebSocket Notifier usa el repository para tracking
            WebSocketNotifier.Uses(NotificationRepository, "Registra notificaciones WebSocket enviadas");
            
            // Los notifiers usan el repository para histórico
            PushNotifier.Uses(NotificationRepository, "Historial de push notifications");
            EmailNotifier.Uses(NotificationRepository, "Historial de email notifications");

            // Relación con la base de datos
            NotificationRepository.Uses(centralDatabase, "Lee y escribe notificaciones e histórico", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(NotificationController, "Envía solicitudes de notificaciones", "HTTP/REST");

            // Relación con Message Queue (consumidor de eventos)
            NotificationController.Uses(messageQueue, "Consume eventos para generar notificaciones", "JMS");

            // Relaciones con sistemas externos
            PushNotifier.Uses(firebase, "Envía notificaciones push", "Firebase API");
            EmailNotifier.Uses(emailProvider, "Envía notificaciones por correo", "SMTP");

            // Relaciones internas adicionales para flujos completos
            WebSocketNotifier.Uses(NotificationController, "Consulta configuración de notificaciones");
            
            // Los notifiers se comunican entre sí para notificaciones multi-canal
            PushNotifier.Uses(EmailNotifier, "Envía notificación por email si push falla");
            EmailNotifier.Uses(PushNotifier, "Complementa notificación por email con push");

            // Relación con otros servicios a través del API Gateway (ya definida en container diagram)
            // Aquí podemos agregar relaciones específicas a nivel de componente si es necesario
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Solo estilos específicos únicos para el Notification Service
            // Los estilos básicos (Component, Spring Boot Controller, Spring Service, Spring Data JPA)
            // ya están definidos en otros diagramas de componentes

            // Estilos específicos para STOMP/WebSocket
            styles.Add(new ElementStyle("STOMP over SockJS") { 
                Background = "#7b1fa2", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });

            // Estilos específicos para tipos de notificación (únicos de este servicio)
            styles.Add(new ElementStyle("WebSocket Notifier") { 
                Background = "#ff6f00", 
                Color = "#000000",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Push Notifier") { 
                Background = "#43a047", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Email Notifier") { 
                Background = "#e53935", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var notificationService = scrumPlatform.Containers.First(c => c.Name == "Notification Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                notificationService,
                "NotificationComponents",
                "Componentes del servicio de Notification"
            );

            // Agregar todos los componentes del Notification Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = scrumPlatform.Containers.First(c => c.Name == "Message Queue");
            var firebase = c4.Model.SoftwareSystems.First(s => s.Name == "Firebase Cloud Messaging");
            var emailProvider = c4.Model.SoftwareSystems.First(s => s.Name == "Email Provider");
            
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(messageQueue);
            componentView.Add(firebase);
            componentView.Add(emailProvider);


        }
    }
}
