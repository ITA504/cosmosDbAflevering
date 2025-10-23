Lavet af:
Rasmus P, Alexander og Lukas S.

Status:
Vi nåede til at man både kunne indlæse alle kundehenvendelserne på siden,
samt at man kunne oprette en ny henvendelse.
Da vi havde mange (!) udfordringer med at oprette henvendelser er vi glade for at have nået disse
og at vi fandt løsningen herpå.

Ser vi på mangler, kunne vi godt tænke os at gøre siden med henvendelser mere overskuelig
så man ikke bare får al data på samme side, men måske kunne klikke på den enkelte henvendelse
og kun se den.
Derudover kunne det også være fedt at kunne sortere i henvendelserne,
eventuelt i kategori.

Vi synes at næste trin ville være at overskueliggøre siden med henvendelser,
så man ikke får al data i hovedet.


--Hvordan man opretter en ny CosmosDB--

Først vil vi oprette en resource group hvor vi skal have in mente at vi med en
student account kun har bestemte locations til rådighed.

Dette gøres med denne kommando:
az group create --name IBasSupportRG --location "swedensouth"

Så laver vi to bash-variabler som kan genbruges:
export DBACCOUNT="ibas-db-account"-$RANDOM          #RANDOM genererer et tilfældigt tal
export RESGRP="IBasSupportRG"

Derefter opretter vi en CosmosDB konto hvor vi igen husker at vi har en student account
og derfor vil bruge free-tier.

Dette gøres med denne kommando:
az cosmosdb create --name $DBACCOUNT --resource-group $RESGRP --enable-free-tier true

Så laver vi endnu en variabel:
export DATABASE="IBasSupportDB"

Så laver vi databasen:
az cosmosdb sql database create --account-name $DBACCOUNT --resource-group $RESGRP --name $DATABASE

Nu skal vi så lave en container hvori der også findes en partitionkey, denne er vigtig.

Først laver vi en variabel:
export CONTAINER="ibassupport"

Så kan vi lave containeren:
az cosmosdb sql container create --account-name $DBACCOUNT --resource-group $RESGRP --database-name $DATABASE --name $CONTAINER --partition-key-path "//category"

Bruger man Macbook skal man kun bruge ét "/" ved partiotionkey.

Nu skulle det hele være oprettet og klar til brug.

