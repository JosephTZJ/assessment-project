-- PostgreSQL DDL for Property Valuation System
-- This script creates the tables, constraints, indexes, and seed data
-- that mirror the in-memory EF Core model used in the .NET API.

-- ===========================================================================
-- Create custom enum type for valuation status
-- ===========================================================================
CREATE TYPE valuation_status AS ENUM ('Draft', 'Submitted', 'InProgress');

-- ===========================================================================
-- PropertyTypes table
-- ===========================================================================
CREATE TABLE property_types (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(100)    NOT NULL,
    code        VARCHAR(10)     NOT NULL,
    is_active   BOOLEAN         NOT NULL DEFAULT TRUE,

    CONSTRAINT uq_property_types_code UNIQUE (code)
);

CREATE INDEX idx_property_types_is_active ON property_types (is_active) WHERE is_active = TRUE;

-- ===========================================================================
-- ValuationRequests table
-- ===========================================================================
CREATE TABLE valuation_requests (
    id                  SERIAL PRIMARY KEY,
    property_address    VARCHAR(200)        NOT NULL,
    property_type_id    INT                 NOT NULL,
    requested_value     DECIMAL(18, 2)      NOT NULL,
    status              valuation_status    NOT NULL DEFAULT 'Draft',
    request_date        TIMESTAMPTZ         NOT NULL DEFAULT NOW(),
    remarks             VARCHAR(500),

    CONSTRAINT fk_valuation_requests_property_type
        FOREIGN KEY (property_type_id)
        REFERENCES property_types (id)
        ON DELETE RESTRICT,

    CONSTRAINT chk_requested_value_positive
        CHECK (requested_value > 0)
);

CREATE INDEX idx_valuation_requests_status ON valuation_requests (status);
CREATE INDEX idx_valuation_requests_property_type_id ON valuation_requests (property_type_id);
CREATE INDEX idx_valuation_requests_request_date ON valuation_requests (request_date DESC);

-- ===========================================================================
-- Seed data: 3 property types matching the in-memory seeder
-- ===========================================================================
INSERT INTO property_types (id, name, code, is_active) VALUES
    (1, 'Residential',  'RES', TRUE),
    (2, 'Commercial',   'COM', TRUE),
    (3, 'Industrial',   'IND', TRUE);

-- Reset sequence to continue after seeded IDs
SELECT setval('property_types_id_seq', (SELECT MAX(id) FROM property_types));
