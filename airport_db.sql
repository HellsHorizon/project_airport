--
-- PostgreSQL database dump
--

\restrict UfTt8OBoOlcn68Zhaom5OeTiLzQ3i7MZOpUPcplknWeNOvRDyvdkEIAlDyLpYb2

-- Dumped from database version 16.13 (Ubuntu 16.13-1.pgdg24.04+1)
-- Dumped by pg_dump version 16.13 (Ubuntu 16.13-1.pgdg24.04+1)

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: update_route_total_stops(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.update_route_total_stops() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    -- Подсчитываем количество остановок для затронутого маршрута
    UPDATE routes
    SET total_stops = (
        SELECT COUNT(*)
        FROM transit_routes
        WHERE route_code = COALESCE(NEW.route_code, OLD.route_code)
    )
    WHERE route_code = COALESCE(NEW.route_code, OLD.route_code);
    RETURN NULL;
END;
$$;


ALTER FUNCTION public.update_route_total_stops() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: aircraft; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.aircraft (
    airport_code character(3) NOT NULL,
    aircraft_code character varying(10) NOT NULL,
    model character varying(50) NOT NULL,
    capacity integer,
    CONSTRAINT aircraft_capacity_check CHECK ((capacity > 0))
);


ALTER TABLE public.aircraft OWNER TO postgres;

--
-- Name: airports; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.airports (
    airport_code character(3) NOT NULL,
    name character varying(100) NOT NULL,
    inn character varying(12) NOT NULL,
    address text,
    city character varying(50) NOT NULL,
    country character varying(50) NOT NULL,
    CONSTRAINT chk_airport_code CHECK ((airport_code ~ '^[A-Z]{3}$'::text))
);


ALTER TABLE public.airports OWNER TO postgres;

--
-- Name: airports_brief; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.airports_brief AS
 SELECT airport_code,
    name,
    city,
    country
   FROM public.airports;


ALTER VIEW public.airports_brief OWNER TO postgres;

--
-- Name: crews; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.crews (
    crew_code integer NOT NULL,
    name character varying(50) NOT NULL
);


ALTER TABLE public.crews OWNER TO postgres;

--
-- Name: jobs; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.jobs (
    job_code integer NOT NULL,
    name character varying(50) NOT NULL,
    description text
);


ALTER TABLE public.jobs OWNER TO postgres;

--
-- Name: personnel; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.personnel (
    airport_code character(3) NOT NULL,
    person_inn character varying(12) NOT NULL,
    full_name character varying(100) NOT NULL,
    job_code integer NOT NULL,
    crew_code integer,
    service_code integer
);


ALTER TABLE public.personnel OWNER TO postgres;

--
-- Name: routes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.routes (
    route_code integer NOT NULL,
    start_airport_code character(3) NOT NULL,
    end_airport_code character(3) NOT NULL,
    flight_hours numeric(5,2) NOT NULL,
    home_airport_code character(3) NOT NULL,
    aircraft_code character varying(10) NOT NULL,
    departure_time timestamp without time zone NOT NULL,
    total_stops integer DEFAULT 0,
    CONSTRAINT chk_flight_hours CHECK ((flight_hours > (0)::numeric))
);


ALTER TABLE public.routes OWNER TO postgres;

--
-- Name: route_details; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.route_details AS
 SELECT r.route_code,
    start_a.name AS start_airport,
    end_a.name AS end_airport,
    r.flight_hours,
    a.model AS aircraft_model,
    home_a.name AS home_airport,
    r.departure_time,
    r.total_stops
   FROM ((((public.routes r
     JOIN public.airports start_a ON ((r.start_airport_code = start_a.airport_code)))
     JOIN public.airports end_a ON ((r.end_airport_code = end_a.airport_code)))
     JOIN public.aircraft a ON (((r.home_airport_code = a.airport_code) AND ((r.aircraft_code)::text = (a.aircraft_code)::text))))
     JOIN public.airports home_a ON ((r.home_airport_code = home_a.airport_code)));


ALTER VIEW public.route_details OWNER TO postgres;

--
-- Name: routes_per_destination; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.routes_per_destination AS
 SELECT end_airport_code,
    count(*) AS route_count
   FROM public.routes
  GROUP BY end_airport_code
 HAVING (count(*) > 1);


ALTER VIEW public.routes_per_destination OWNER TO postgres;

--
-- Name: services; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.services (
    service_code integer NOT NULL,
    name character varying(50) NOT NULL
);


ALTER TABLE public.services OWNER TO postgres;

--
-- Name: transit_routes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.transit_routes (
    route_code integer NOT NULL,
    stop_number integer NOT NULL,
    stop_airport_code character(3) NOT NULL,
    arrival_time timestamp without time zone NOT NULL,
    departure_time timestamp without time zone NOT NULL,
    CONSTRAINT chk_stop_number CHECK ((stop_number > 0)),
    CONSTRAINT chk_times CHECK ((arrival_time < departure_time))
);


ALTER TABLE public.transit_routes OWNER TO postgres;

--
-- Data for Name: aircraft; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.aircraft (airport_code, aircraft_code, model, capacity) FROM stdin;
SVO	A320-001	Airbus A320	180
SVO	B737-200	Boeing 737	160
DME	A330-300	Airbus A330	300
LED	SSJ-100	Sukhoi Superjet 100	98
\.


--
-- Data for Name: airports; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.airports (airport_code, name, inn, address, city, country) FROM stdin;
SVO	Шереметьево	7712345678	Московская обл., Химки	Москва	Россия
DME	Домодедово	7733445566	Домодедовский р-н	Москва	Россия
LED	Пулково	7812345679	ул. Пилотов, 18	Санкт-Петербург	Россия
KZN	Казань	1612345670	Казань, аэропорт	Казань	Россия
AER	Сочи	2312345671	Адлерский р-н	Сочи	Россия
\.


--
-- Data for Name: crews; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.crews (crew_code, name) FROM stdin;
101	Экипаж Alpha
102	Экипаж Bravo
\.


--
-- Data for Name: jobs; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.jobs (job_code, name, description) FROM stdin;
1	Пилот	Командир воздушного судна
2	Второй пилот	Помощник командира
3	Бортпроводник	Обслуживание пассажиров
4	Инженер	Техническое обслуживание
\.


--
-- Data for Name: personnel; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.personnel (airport_code, person_inn, full_name, job_code, crew_code, service_code) FROM stdin;
SVO	501234567890	Иванов Иван Иванович	1	101	\N
SVO	512345678901	Петров Петр Петрович	2	101	\N
SVO	523456789012	Сидорова Анна Сергеевна	3	101	\N
DME	534567890123	Козлов Дмитрий Николаевич	1	102	\N
LED	545678901234	Михайлова Елена Владимировна	3	\N	202
\.


--
-- Data for Name: routes; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.routes (route_code, start_airport_code, end_airport_code, flight_hours, home_airport_code, aircraft_code, departure_time, total_stops) FROM stdin;
1001	SVO	LED	1.50	SVO	A320-001	2025-06-01 08:00:00	0
1002	DME	KZN	2.00	DME	A330-300	2025-06-01 10:30:00	0
1003	LED	AER	3.00	LED	SSJ-100	2025-06-01 12:00:00	0
1005	SVO	LED	1.50	SVO	A320-001	2025-06-02 18:00:00	0
1004	SVO	AER	2.50	SVO	B737-200	2025-06-02 09:00:00	1
\.


--
-- Data for Name: services; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.services (service_code, name) FROM stdin;
201	Служба безопасности
202	Медицинская служба
\.


--
-- Data for Name: transit_routes; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.transit_routes (route_code, stop_number, stop_airport_code, arrival_time, departure_time) FROM stdin;
1004	1	KZN	2025-06-02 11:30:00	2025-06-02 12:15:00
\.


--
-- Name: aircraft aircraft_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.aircraft
    ADD CONSTRAINT aircraft_pkey PRIMARY KEY (airport_code, aircraft_code);


--
-- Name: airports airports_inn_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.airports
    ADD CONSTRAINT airports_inn_key UNIQUE (inn);


--
-- Name: airports airports_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.airports
    ADD CONSTRAINT airports_pkey PRIMARY KEY (airport_code);


--
-- Name: crews crews_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.crews
    ADD CONSTRAINT crews_pkey PRIMARY KEY (crew_code);


--
-- Name: jobs jobs_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.jobs
    ADD CONSTRAINT jobs_pkey PRIMARY KEY (job_code);


--
-- Name: personnel personnel_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personnel
    ADD CONSTRAINT personnel_pkey PRIMARY KEY (airport_code, person_inn);


--
-- Name: routes routes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.routes
    ADD CONSTRAINT routes_pkey PRIMARY KEY (route_code);


--
-- Name: services services_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.services
    ADD CONSTRAINT services_pkey PRIMARY KEY (service_code);


--
-- Name: transit_routes transit_routes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.transit_routes
    ADD CONSTRAINT transit_routes_pkey PRIMARY KEY (route_code, stop_number);


--
-- Name: idx_personnel_crew_code; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_personnel_crew_code ON public.personnel USING btree (crew_code);


--
-- Name: idx_personnel_job_code; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_personnel_job_code ON public.personnel USING btree (job_code);


--
-- Name: idx_routes_departure_time; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_routes_departure_time ON public.routes USING btree (departure_time);


--
-- Name: idx_routes_end_airport; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_routes_end_airport ON public.routes USING btree (end_airport_code);


--
-- Name: idx_transit_route_code; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_transit_route_code ON public.transit_routes USING btree (route_code);


--
-- Name: idx_transit_stop_airport; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_transit_stop_airport ON public.transit_routes USING btree (stop_airport_code);


--
-- Name: transit_routes trg_update_route_stops; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_update_route_stops AFTER INSERT OR DELETE OR UPDATE ON public.transit_routes FOR EACH ROW EXECUTE FUNCTION public.update_route_total_stops();


--
-- Name: aircraft aircraft_airport_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.aircraft
    ADD CONSTRAINT aircraft_airport_code_fkey FOREIGN KEY (airport_code) REFERENCES public.airports(airport_code) ON DELETE CASCADE;


--
-- Name: personnel personnel_airport_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personnel
    ADD CONSTRAINT personnel_airport_code_fkey FOREIGN KEY (airport_code) REFERENCES public.airports(airport_code);


--
-- Name: personnel personnel_crew_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personnel
    ADD CONSTRAINT personnel_crew_code_fkey FOREIGN KEY (crew_code) REFERENCES public.crews(crew_code) ON DELETE SET NULL;


--
-- Name: personnel personnel_job_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personnel
    ADD CONSTRAINT personnel_job_code_fkey FOREIGN KEY (job_code) REFERENCES public.jobs(job_code);


--
-- Name: personnel personnel_service_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.personnel
    ADD CONSTRAINT personnel_service_code_fkey FOREIGN KEY (service_code) REFERENCES public.services(service_code) ON DELETE SET NULL;


--
-- Name: routes routes_end_airport_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.routes
    ADD CONSTRAINT routes_end_airport_code_fkey FOREIGN KEY (end_airport_code) REFERENCES public.airports(airport_code);


--
-- Name: routes routes_home_airport_code_aircraft_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.routes
    ADD CONSTRAINT routes_home_airport_code_aircraft_code_fkey FOREIGN KEY (home_airport_code, aircraft_code) REFERENCES public.aircraft(airport_code, aircraft_code);


--
-- Name: routes routes_start_airport_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.routes
    ADD CONSTRAINT routes_start_airport_code_fkey FOREIGN KEY (start_airport_code) REFERENCES public.airports(airport_code);


--
-- Name: transit_routes transit_routes_route_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.transit_routes
    ADD CONSTRAINT transit_routes_route_code_fkey FOREIGN KEY (route_code) REFERENCES public.routes(route_code) ON DELETE CASCADE;


--
-- Name: transit_routes transit_routes_stop_airport_code_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.transit_routes
    ADD CONSTRAINT transit_routes_stop_airport_code_fkey FOREIGN KEY (stop_airport_code) REFERENCES public.airports(airport_code);


--
-- PostgreSQL database dump complete
--

\unrestrict UfTt8OBoOlcn68Zhaom5OeTiLzQ3i7MZOpUPcplknWeNOvRDyvdkEIAlDyLpYb2

