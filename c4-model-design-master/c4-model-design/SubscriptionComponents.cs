using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class SubscriptionComponents
    {
        private readonly C4 c4;

        // Components del Subscription Service
        public Component SubscriptionController { get; private set; }
        public Component PaymentController { get; private set; }
        public Component BillingService { get; private set; }
        public Component WebhookHandler { get; private set; }
        public Component SubscriptionRepository { get; private set; }

        public SubscriptionComponents(C4 c4)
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
            // Buscar el contenedor Subscription Service - FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var subscriptionService = managewise.Containers.First(c => c.Name == "Subscription Service");

            // Crear componentes del Subscription Service
            SubscriptionController = subscriptionService.AddComponent(
                "Subscription Controller",
                "CRUD de suscripciones y planes",
                "Spring Boot Controller"
            );

            PaymentController = subscriptionService.AddComponent(
                "Payment Controller",
                "Procesamiento de pagos internos",
                "Spring Boot Controller"
            );

            BillingService = subscriptionService.AddComponent(
                "Billing Service",
                "Lógica de facturación y renovaciones automáticas",
                "Spring Service"
            );

            WebhookHandler = subscriptionService.AddComponent(
                "Webhook Handler",
                "Maneja webhooks para eventos de pago",
                "Spring Service"
            );

            SubscriptionRepository = subscriptionService.AddComponent(
                "Subscription Repository",
                "Acceso a datos de suscripciones en BD centralizada",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados - FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = managewise.Containers.First(c => c.Name == "Message Queue");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");

            // Relaciones entre componentes del Subscription Service
            // Controllers -> Services
            SubscriptionController.Uses(BillingService, "Ejecuta lógica de facturación");
            PaymentController.Uses(BillingService, "Procesa pagos y actualiza estados");
            
            // Controllers -> Repository
            SubscriptionController.Uses(SubscriptionRepository, "CRUD de suscripciones");
            PaymentController.Uses(SubscriptionRepository, "Actualiza estados de pago");
            WebhookHandler.Uses(SubscriptionRepository, "Actualiza suscripciones basado en webhooks");
            
            // Services -> Repository
            BillingService.Uses(SubscriptionRepository, "Actualiza estados de suscripción");

            // Services internos se comunican entre sí
            PaymentController.Uses(WebhookHandler, "Procesa webhooks recibidos");
            WebhookHandler.Uses(BillingService, "Notifica eventos de pago para procesamiento");

            // Relación con la base de datos
            SubscriptionRepository.Uses(centralDatabase, "Lee y escribe datos de suscripciones y pagos", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(SubscriptionController, "Envía solicitudes de gestión de suscripciones", "HTTP/REST");
            apiGateway.Uses(PaymentController, "Envía solicitudes de procesamiento de pagos", "HTTP/REST");

            // Relación con Message Queue
            SubscriptionController.Uses(messageQueue, "Publica eventos de cambio de suscripción", "JMS");
            BillingService.Uses(messageQueue, "Publica eventos de facturación y renovación", "JMS");

            // Relaciones con otros servicios
            BillingService.Uses(projectService, "Valida límites de plan para proyectos", "HTTP/REST");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // REMOVED DUPLICATE STYLES - These are already defined in IAMComponents.cs:
            // - Tags.Component
            // - "Spring Boot Controller" 
            // - "Spring Service"
            // - "Spring Data JPA"

            // Keep only unique styles for subscription-specific components
            styles.Add(new ElementStyle("Subscription Management") { 
                Background = "#3949ab", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Payment Processing") { 
                Background = "#43a047", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Billing Service") { 
                Background = "#8e24aa", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Webhook Handler") { 
                Background = "#e53935", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
        }

        private void CreateView()
        {
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var subscriptionService = managewise.Containers.First(c => c.Name == "Subscription Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                subscriptionService,
                "SubscriptionComponents",
                "Componentes del servicio de Subscriptions and Payments"
            );

            // Agregar todos los componentes del Subscription Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var messageQueue = managewise.Containers.First(c => c.Name == "Message Queue");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(messageQueue);
            componentView.Add(projectService);
        }
    }
}