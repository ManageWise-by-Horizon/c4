using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ContainerDiagram
    {
        private readonly C4 c4;

        // Frontend containers
        public Container LandingPage { get; private set; }
        public Container WebApp { get; private set; }
        public Container MobileApp { get; private set; }

        // Backend containers
        public Container ApiGateway { get; private set; }
        public Container IamService { get; private set; }
        public Container ProfileService { get; private set; }
        public Container SubscriptionService { get; private set; }
        public Container ProjectService { get; private set; }
        public Container ScrumArtifactsService { get; private set; }
        public Container AiService { get; private set; }
        public Container NotificationService { get; private set; }

        // Databases
        public Container CentralDatabase { get; private set; }
        public Container AiDatabase { get; private set; }
        public Container MessageQueue { get; private set; }

        public ContainerDiagram(C4 c4)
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
            // Obtener el sistema principal
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");

            // Frontend containers
            LandingPage = scrumPlatform.AddContainer(
                "Landing Page",
                "Página de aterrizaje para marketing y registro",
                "Next.js"
            );
            LandingPage.AddTags("Landing Page");

            WebApp = scrumPlatform.AddContainer(
                "Web Application",
                "Aplicación web responsive para gestión de proyectos Scrum",
                "Next.js, React"
            );
            WebApp.AddTags("Web Browser");

            MobileApp = scrumPlatform.AddContainer(
                "Mobile Application",
                "Aplicación móvil nativa para acceso desde dispositivos móviles",
                "React Native"
            );
            MobileApp.AddTags("Mobile App");

            // Backend containers
            ApiGateway = scrumPlatform.AddContainer(
                "API Gateway",
                "Punto de entrada único para todas las APIs, maneja autenticación y enrutamiento",
                "Spring Cloud Gateway"
            );
            ApiGateway.AddTags("API Gateway");

            IamService = scrumPlatform.AddContainer(
                "IAM Service",
                "Gestiona autenticación, autorización y control de acceso",
                "Spring Boot, Spring Security, OAuth 2.0, JWT"
            );

            ProfileService = scrumPlatform.AddContainer(
                "Profile Service",
                "Gestiona perfiles de usuario y preferencias",
                "Spring Boot"
            );

            SubscriptionService = scrumPlatform.AddContainer(
                "Subscription Service",
                "Gestiona suscripciones, planes y pagos",
                "Spring Boot"
            );

            ProjectService = scrumPlatform.AddContainer(
                "Project Management Service",
                "Gestiona proyectos, equipos y elementos básicos de gestión",
                "Spring Boot"
            );

            ScrumArtifactsService = scrumPlatform.AddContainer(
                "Scrum Artifacts Service",
                "Servicio especializado en la gestión completa de artefactos Scrum",
                "Spring Boot"
            );

            AiService = scrumPlatform.AddContainer(
                "AI Integration Service",
                "Servicio de inteligencia artificial para autocompletado y generación de contenido",
                "FastAPI, Python"
            );

            NotificationService = scrumPlatform.AddContainer(
                "Notification Service",
                "Gestiona notificaciones push y en tiempo real",
                "Spring Boot"
            );

            // Databases and infrastructure
            CentralDatabase = scrumPlatform.AddContainer(
                "Centralized Database",
                "Base de datos principal que almacena todos los datos transaccionales",
                "PostgreSQL"
            );
            CentralDatabase.AddTags("Database");

            AiDatabase = scrumPlatform.AddContainer(
                "AI Database",
                "Base de datos especializada para IA: modelos entrenados, datasets, logs",
                "PostgreSQL"
            );
            AiDatabase.AddTags("Database");

            MessageQueue = scrumPlatform.AddContainer(
                "Message Queue",
                "Cola de mensajes para comunicación asíncrona",
                "ActiveMQ"
            );
            MessageQueue.AddTags("Message Broker");
        }

        private void AddRelationships()
        {
            // Obtener actores y sistemas externos
            var teamLeader = c4.Model.People.First(p => p.Name == "Team Leader");
            var teamMember = c4.Model.People.First(p => p.Name == "Team Member");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");
            var firebase = c4.Model.SoftwareSystems.First(s => s.Name == "Firebase Cloud Messaging");
            var grokAI = c4.Model.SoftwareSystems.First(s => s.Name == "Grok AI");
            var emailProvider = c4.Model.SoftwareSystems.First(s => s.Name == "Email Provider");

            // Relationships - Users to frontend
            teamLeader.Uses(WebApp, "Usa para gestionar proyectos");
            teamLeader.Uses(MobileApp, "Accede desde dispositivos móviles");
            teamLeader.Uses(LandingPage, "Visita para registro e información");
            
            teamMember.Uses(WebApp, "Gestiona backlog del producto");
            teamMember.Uses(MobileApp, "Revisa y prioriza desde móvil");
            teamMember.Uses(LandingPage, "Visita para registro e información");

            // Relationships - Frontend communication
            LandingPage.Uses(WebApp, "Redirige usuarios y comparte información de registro", "HTTPS/REST");
            LandingPage.Uses(MobileApp, "Redirige usuarios y comparte información de registro", "HTTPS/REST");

            // Relationships - Frontend to backend
            WebApp.Uses(ApiGateway, "Realiza llamadas API", "HTTPS/REST");
            MobileApp.Uses(ApiGateway, "Realiza llamadas API", "HTTPS/REST");

            // Relationships - API Gateway to services
            ApiGateway.Uses(IamService, "Autentica y autoriza", "HTTP/REST");
            ApiGateway.Uses(ProfileService, "Gestiona perfiles", "HTTP/REST");
            ApiGateway.Uses(SubscriptionService, "Gestiona suscripciones", "HTTP/REST");
            ApiGateway.Uses(ProjectService, "Gestiona proyectos", "HTTP/REST");
            ApiGateway.Uses(ScrumArtifactsService, "Gestiona artefactos Scrum", "HTTP/REST");
            ApiGateway.Uses(AiService, "Servicios de IA", "HTTP/REST");
            ApiGateway.Uses(NotificationService, "Gestiona notificaciones", "HTTP/REST");

            // Relationships - Services to centralized database
            IamService.Uses(CentralDatabase, "Lee y escribe datos de usuarios, roles y permisos", "JDBC");
            ProfileService.Uses(CentralDatabase, "Lee y escribe perfiles y preferencias", "JDBC");
            SubscriptionService.Uses(CentralDatabase, "Lee y escribe suscripciones y pagos", "JDBC");
            ProjectService.Uses(CentralDatabase, "Lee y escribe proyectos, épicas, historias y tareas", "JDBC");
            ScrumArtifactsService.Uses(CentralDatabase, "Lee y escribe todos los artefactos Scrum", "JDBC");
            NotificationService.Uses(CentralDatabase, "Lee y escribe notificaciones e historial", "JDBC");

            // Relationships - AI Service to AI database
            AiService.Uses(AiDatabase, "Lee y escribe modelos de IA, datasets y métricas", "SQLAlchemy/PostgreSQL");

            // Relationships - Services to cache and messaging
            ProfileService.Uses(MessageQueue, "Publica eventos de cambio de plan", "JMS");
            ProjectService.Uses(MessageQueue, "Publica eventos de proyecto", "JMS");
            NotificationService.Uses(MessageQueue, "Consume eventos para notificaciones", "JMS");

            // Relationships - Services to external systems
            ScrumArtifactsService.Uses(googleMeet, "Crea reuniones para ceremonias", "Google Meet API");
            NotificationService.Uses(firebase, "Envía notificaciones push", "Firebase API");
            AiService.Uses(grokAI, "Consulta modelos de IA", "HTTPS/REST");
            IamService.Uses(emailProvider, "Envía correo de restablecimiento de contraseña", "SMTP/REST");

            // Relationships - Inter-service communication
            ProjectService.Uses(AiService, "Solicita generación de contenido", "HTTP/REST");
            SubscriptionService.Uses(ProjectService, "Valida límites de plan", "HTTP/REST");
            IamService.Uses(ProfileService, "Valida permisos de perfil", "HTTP/REST");
            ProjectService.Uses(ScrumArtifactsService, "Consulta artefactos Scrum", "HTTP/REST");
            ScrumArtifactsService.Uses(ProjectService, "Obtiene información de proyectos", "HTTP/REST");
            ScrumArtifactsService.Uses(AiService, "Solicita generación de contenido Scrum", "HTTP/REST");
            ScrumArtifactsService.Uses(NotificationService, "Notifica eventos de ceremonias", "HTTP/REST");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Container styles
            styles.Add(new ElementStyle(Tags.Container) { Background = "#f8961e", Color = "#000000" });
            
            // API Gateway con color diferenciativo (púrpura distintivo)
            styles.Add(new ElementStyle("API Gateway") { Background = "#6a4c93", Color = "#ffffff", Shape = Shape.RoundedBox });
            
            // Specific container types
            styles.Add(new ElementStyle("Web Browser") { Background = "#264653", Color = "#ffffff", Shape = Shape.WebBrowser });
            styles.Add(new ElementStyle("Mobile App") { Background = "#f4a261", Color = "#ffffff", Shape = Shape.MobileDevicePortrait });
            styles.Add(new ElementStyle("Landing Page") { Background = "#2a9d8f", Color = "#ffffff" });
            styles.Add(new ElementStyle("Database") { Background = "#d62828", Color = "#ffffff", Shape = Shape.Cylinder });
            styles.Add(new ElementStyle("Message Broker") { Background = "#4ecdc4", Color = "#000000", Shape = Shape.Pipe });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            
            var containerView = c4.ViewSet.CreateContainerView(
                scrumPlatform,
                "Containers",
                "Diagrama de contenedores mostrando la arquitectura de microservicios con base de datos centralizada + AI"
            );

            containerView.AddAllContainers();
            containerView.AddAllPeople();
            containerView.AddAllSoftwareSystems();
        }
    }
}
